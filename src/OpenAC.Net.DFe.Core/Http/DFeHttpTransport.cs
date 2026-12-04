using System;
#if NETFRAMEWORK && !NET48_OR_GREATER
using System.Net;
#endif
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OpenAC.Net.DFe.Core.Http;

/// <summary>Transporte desktop com pool por certificado, TLS, proxy, perfil e host.</summary>
public class DFeHttpTransport : DFeHttpTransportBase, IDisposable
{
    private readonly DFeHttpClientPool pool;

#if NETFRAMEWORK && !NET48_OR_GREATER
    private static readonly SemaphoreSlim tlsLock = new(1, 1);
#endif

    /// <summary>Instância compartilhada para consumidores sem injeção de dependências.</summary>
    public static DFeHttpTransport Instance { get; } = new();

    /// <summary>Cria um transporte que usa o pool compartilhado.</summary>
    public DFeHttpTransport() : this(DFeHttpClientPool.Instance) { }

    private DFeHttpTransport(DFeHttpClientPool pool) => this.pool = pool;

    /// <summary>Cria um transporte com pool próprio, que pode ser descartado ao fim de um lote.</summary>
    public static DFeHttpTransport CreateScoped() => new(new DFeHttpClientPool());

    /// <inheritdoc />
    protected override async Task<HttpResponseMessage> SendCoreAsync(HttpRequestMessage request,
        DFeHttpTransportOptions options, CancellationToken cancellationToken)
    {
        if (options.Certificate != null)
            Common.DFeCertificadosConfigBase.ValidarCertificado(options.Certificate, options.MargemValidadeCertificado);
        using var lease = pool.Acquire(options, request.RequestUri!);

        // O empréstimo permanece ativo até terminar o corpo, inclusive se a entrada expirar.
        return await lease.Pipeline.ExecuteAsync(async token =>
        {
#if NETFRAMEWORK && !NET48_OR_GREATER
            // A configuração é global. Evita que envios do transporte sobrescrevam o TLS uns dos outros.
            await tlsLock.WaitAsync(token).ConfigureAwait(false);
            var previousProtocols = ServicePointManager.SecurityProtocol;
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)options.Protocols;
#endif
                return await lease.Client.SendAsync(request, HttpCompletionOption.ResponseContentRead, token)
                    .ConfigureAwait(false);
#if NETFRAMEWORK && !NET48_OR_GREATER
            }
            finally
            {
                ServicePointManager.SecurityProtocol = previousProtocols;
                tlsLock.Release();
            }
#endif
        }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Descarta o pool próprio. O pool compartilhado pertence ao processo.</summary>
    public void Dispose()
    {
        if (pool != DFeHttpClientPool.Instance)
            pool.Dispose();
    }
}
