using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using XmlIsValid_CORE.Domain.Interfaces;
using XmlIsValid_CORE.Handler.Commands;
using XmlIsValid_CORE.Handler.Core;
using XmlIsValid_CORE.Handler.Responses;
using XmlIsValid_CORE.Utilities;


namespace XmlIsValid_CORE.Handler.Features.XsdValid
{
    public class ValidXmlNfeHandler : IHandler<XsdCommandFile, ResponseResultin>
    {
        private readonly IUnitofWork _wow;

        public async Task<ResponseResultin> ExecuteAsync(XsdCommandFile request)
        {
            var result = new ResponseResultin();
           
                try
                {
                    if (request.Content.CanSeek)
                        request.Content.Position = 0;

                    // Carrega XDocument (sincrono - XDocument.LoadAsync usado para streams grandes)
                    var doc = await XDocument.LoadAsync(request.Content, LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo, CancellationToken.None);

                    // 1) Validações estruturais básicas (existência de tags principais)
                    CheckRequiredTags(doc, result);

                    // 2) Validar contra XSD oficial
                    ValidateAgainstXsds(doc, result);

                    // 3) Validar assinatura XML (XMLDSig)
                    ValidateXmlSignature(doc, result);

                    //// 4) Validar chave da NFe (44 dígitos + dígito verificador)
                    ValidateChaveNFe(doc, result);

                    //// 5) Validações de negócio básicas
                    //ValidateBusinessRules(doc, result);
                }
                catch (XmlException xe)
                {
                    result.Erros.Add($"XML inválido: {xe.Message}");
                }
                catch (Exception ex)
                {
                    result.Erros.Add($"Erro ao validar XML: {ex.Message}");
                }

                var erros = result.Erros;
                if (erros.Any())
                {
                    return ResponseResultin.Invalido(erros);

                }

                return erros.Any()
                     ? ResponseResultin.Invalido(erros)
                     : ResponseResultin.Sucesso();

           
        }
        private void CheckRequiredTags(XDocument doc, ResponseResultin result)
        {

            XElement infNFe = doc.Descendants().FirstOrDefault(n => n.Name.LocalName == "infNFe");
            if (infNFe == null) result.Erros.Add("Tag <infNFe> não encontrada ou XML não corresponde a uma NF-e.");

            XElement ide = doc.Descendants().FirstOrDefault(n => n.Name.LocalName == "ide");
            if (ide == null) result.Erros.Add("Tag <ide> ausente.");
            

            XElement emit = doc.Descendants().FirstOrDefault(n => n.Name.LocalName == "emit");
            if (emit == null)result.Erros.Add("Tag <emit> ausente.");
            

            XElement dest = doc.Descendants().FirstOrDefault(n => n.Name.LocalName == "dest");
            if (dest == null) result.Erros.Add("Tag <dest> ausente.");
            

            XElement det = doc.Descendants().FirstOrDefault(n => n.Name.LocalName == "det");
            if (det == null) result.Erros.Add("Tag <det> (itens) ausente.");
        }

        private void ValidateAgainstXsds(XDocument doc, ResponseResultin result)
        {
            // Carrega todos XSDs da pasta
            var settings = new XmlReaderSettings();
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessIdentityConstraints;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessInlineSchema;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessSchemaLocation;

            var schemaSet = new XmlSchemaSet();

            var xsdfiles = _wow.XmlRepository.ObterXsdsNfeAsync("4.00").Result;

            if (xsdfiles.Count == 0)
            {
                result.Erros.Add($"Nenhum XSD encontrado.");
                return;
            }

            foreach (var xsd in xsdfiles)
            {
                using var ms = new MemoryStream(xsd.Content);
                using var reader = XmlReader.Create(ms);

                schemaSet.Add(xsd.Namespace, reader);
            }

            try
            {
                schemaSet.CompilationSettings = new XmlSchemaCompilationSettings() { EnableUpaCheck = true };
                schemaSet.Compile();
            }
            catch (Exception ex)
            {
                result.Erros.Add($"Erro ao compilar XSDs: {ex.Message}");
                return;
            }

            settings.Schemas = schemaSet;
            settings.ValidationEventHandler += (sender, args) =>
            {
                if (args.Severity == XmlSeverityType.Error)
                    result.Erros.Add($"XSD ERROR: {args.Message}");
                else
                    result.Erros.Add($"XSD WARNING: {args.Message}");
            };

            // Validar XDocument em relação ao  schemas
            try
            {
                using var reader = doc.CreateReader();
                using var validatingReader = XmlReader.Create(reader, settings);
                while (validatingReader.Read()) { /* a validação ocorre durante a leitura */ }
            }
            catch (XmlException xe)
            {
                result.Erros.Add($"Erro durante validação XSD: {xe.Message}");
            }
            catch (Exception ex)
            {
                result.Erros.Add($"Erro na validação XSD: {ex.Message}");
            }
        }

        private void ValidateXmlSignature(XDocument doc, ResponseResultin result)
        {
            // Converter XDocument → XmlDocument
            var xmlDoc = new XmlDocument
            {
                PreserveWhitespace = true
            };

            using (var reader = doc.CreateReader())
            {
                xmlDoc.Load(reader);
            }

            // Localizar Signature
            var signatureNode = xmlDoc.GetElementsByTagName("Signature")
                                       .OfType<XmlElement>()
                                       .FirstOrDefault();

            if (signatureNode == null)
            {
                result.Erros.Add("Assinatura digital (Signature) não encontrada no XML.");
                return;
            }

            // Carregar assinatura
            var signedXml = new SignedXml(xmlDoc);
            signedXml.LoadXml(signatureNode);

            // Validar assinatura
            bool assinaturaValida = signedXml.CheckSignature();

            if (!assinaturaValida)
            {
                result.Erros.Add("Assinatura digital inválida.");
            }
        }

        private void ValidateChaveNFe(XDocument doc, ResponseResultin result)
        {
            // Pega chNFe: pode estar em <chNFe> ou no atributo Id de infNFe (Id="NFeXXXXXXXX...")
            var chNFe = doc.Descendants().FirstOrDefault(n => n.Name.LocalName == "chNFe")?.Value
                        ?? doc.Descendants().FirstOrDefault(n => n.Name.LocalName == "infNFe")?.Attribute("Id")?.Value;

            if (string.IsNullOrWhiteSpace(chNFe))
            {
                result.Erros.Add("Chave da NF-e (chNFe) não encontrada.");
                return;
            }

            if(ValidationFunction.KeyValidFormat(chNFe)
                && ValidationFunction.ValidDigitVerificator(chNFe))
            {
                return; // Chave válida
            }
            else
            {
                result.Erros.Add($"Chave da NF-e deve ter 44 dígitos.");
            }
        }

    }
}
