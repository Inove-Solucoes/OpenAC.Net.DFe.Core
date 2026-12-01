using System.Xml.Linq;
using OpenAC.Net.DFe.Core.Tests.Serializer.Models;

namespace OpenAC.Net.DFe.Core.Tests.Serializer;

public class OccurrenceAndValidationSerializerTests
{
    [Test]
    public async Task OptionalBlankStringsAreOmittedWithoutHidingRequiredFields()
    {
        // Regressão de email/xInfComp vazios após a migração do serializador.
        foreach (var blank in new string?[] { null, string.Empty, "   ", "\t\r\n" })
        {
            var model = new OccurrenceTestModel
            {
                CampoObrigatorio = "",
                CampoOpcional = blank,
                AtributoOpcional = blank,
                CDataOpcional = blank,
                NumeroOpcional = blank,
                NumeroPreenchido = blank
            };
            var root = XDocument.Parse(model.GetXml()).Root!;
            await Assert.That(root.Element("campoOpcional")).IsNull();
            await Assert.That(root.Attribute("atributoOpcional")).IsNull();
            await Assert.That(root.Element("cdataOpcional")).IsNull();
            await Assert.That(root.Element("numeroOpcional")).IsNull();
            await Assert.That(root.Element("numeroPreenchido")).IsNull();
            await Assert.That(root.Element("campoObrigatorio")).IsNotNull();
        }
    }

    [Test]
    public async Task OptionalTextAndZeroArePreserved()
    {
        var model = new OccurrenceTestModel
        {
            CampoObrigatorio = "Obrigatório",
            CampoOpcional = " texto ",
            AtributoOpcional = " valor ",
            CDataOpcional = "conteúdo",
            NumeroOpcional = "0",
            NumeroPreenchido = "0"
        };
        var root = XDocument.Parse(model.GetXml()).Root!;
        await Assert.That(root.Element("campoOpcional")?.Value).IsEqualTo("texto");
        await Assert.That(root.Attribute("atributoOpcional")?.Value).IsEqualTo("valor");
        await Assert.That(root.Element("cdataOpcional")?.Value).IsEqualTo("conteúdo");
        await Assert.That(root.Element("numeroOpcional")?.Value).IsEqualTo("0");
        await Assert.That(root.Element("numeroPreenchido")?.Value).IsEqualTo("00000");
    }
    [Test]
    public async Task TestOcorrenciaMaiorQueZeroOmittedWhenZero()
    {
        var model = new OccurrenceTestModel
        {
            CampoObrigatorio = "Teste",
            CampoMaiorQueZero = 0m,
            CampoOpcional = null,
            CampoCondicional = 5 // <= 10 -> ShouldSerialize returns false
        };

        var xml = model.GetXml();
        var xDoc = XDocument.Parse(xml);

        await Assert.That(xDoc.Root?.Element("campoObrigatorio")).IsNotNull();
        await Assert.That(xDoc.Root?.Element("campoOpcional")).IsNull();
        await Assert.That(xDoc.Root?.Element("campoMaiorQueZero")).IsNull();
        await Assert.That(xDoc.Root?.Element("campoCondicional")).IsNull();
    }

    [Test]
    public async Task TestOcorrenciaMaiorQueZeroIncludedWhenGreaterThanZero()
    {
        var model = new OccurrenceTestModel
        {
            CampoObrigatorio = "Teste",
            CampoMaiorQueZero = 15.50m,
            CampoOpcional = "Preenchido",
            CampoCondicional = 20 // > 10 -> ShouldSerialize returns true
        };

        var xml = model.GetXml();
        var xDoc = XDocument.Parse(xml);

        await Assert.That(xDoc.Root?.Element("campoObrigatorio")?.Value).IsEqualTo("Teste");
        await Assert.That(xDoc.Root?.Element("campoOpcional")?.Value).IsEqualTo("Preenchido");
        await Assert.That(xDoc.Root?.Element("campoMaiorQueZero")?.Value).IsEqualTo("15.50");
        await Assert.That(xDoc.Root?.Element("campoCondicional")?.Value).IsEqualTo("20");
    }

    [Test]
    [Arguments("")]
    [Arguments("   ")]
    public async Task TestOcorrenciaNaoObrigatoriaOmittedWhenEmptyString(string vazio)
    {
        var model = new OccurrenceTestModel
        {
            CampoObrigatorio = "Teste",
            CampoOpcional = vazio
        };

        var xml = model.GetXml();
        var xDoc = XDocument.Parse(xml);

        await Assert.That(xDoc.Root?.Element("campoOpcional")).IsNull();
    }

    [Test]
    public async Task TestOcorrenciaObrigatoriaIncludedWhenEmptyString()
    {
        var model = new OccurrenceTestModel
        {
            CampoObrigatorio = string.Empty
        };

        var xml = model.GetXml();
        var xDoc = XDocument.Parse(xml);

        await Assert.That(xDoc.Root?.Element("campoObrigatorio")?.Value).IsEqualTo(string.Empty);
    }
}
