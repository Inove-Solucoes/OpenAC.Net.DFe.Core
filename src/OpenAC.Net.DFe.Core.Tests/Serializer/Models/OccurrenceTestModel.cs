using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Document;
using OpenAC.Net.DFe.Core.Serializer;

namespace OpenAC.Net.DFe.Core.Tests.Serializer.Models;

[DFeRoot("OccurrenceRoot")]
public partial class OccurrenceTestModel : DFeDocument<OccurrenceTestModel>
{
    [DFeElement(TipoCampo.Str, "campoObrigatorio", Ocorrencia = Ocorrencia.Obrigatoria)]
    public string CampoObrigatorio { get; set; } = string.Empty;

    [DFeElement(TipoCampo.Str, "campoOpcional", Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? CampoOpcional { get; set; }

    [DFeElement(TipoCampo.De2, "campoMaiorQueZero", Ocorrencia = Ocorrencia.MaiorQueZero)]
    public decimal CampoMaiorQueZero { get; set; }

    [DFeElement(TipoCampo.Int, "campoCondicional")]
    public int CampoCondicional { get; set; }

    // Exercita os formatos opcionais que antes produziam conteúdo vazio.
    [DFeAttribute(TipoCampo.Str, "atributoOpcional", Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? AtributoOpcional { get; set; }

    [DFeElement(TipoCampo.Str, "cdataOpcional", UseCData = true, Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? CDataOpcional { get; set; }

    [DFeElement(TipoCampo.StrNumber, "numeroOpcional", Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? NumeroOpcional { get; set; }

    [DFeElement(TipoCampo.StrNumberFill, "numeroPreenchido", Min = 5, Ocorrencia = Ocorrencia.NaoObrigatoria)]
    public string? NumeroPreenchido { get; set; }

    public bool ShouldSerializeCampoCondicional() => CampoCondicional > 10;
}
