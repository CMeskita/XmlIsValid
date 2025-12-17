
namespace XmlIsValid_CORE.Domain.Entities
{
    public class XmlSchemaDefinition
    {
        public XmlSchemaDefinition(string nome, string versao, string @namespace, byte[] conteudo)
        {
            Id = new Guid().ToString().ToUpper(); ;
            FileName = nome;
            Version = versao;
            Namespace = @namespace;
            Content = conteudo;
            Register = DateTime.UtcNow.ToString("dd-MM-YYYY");

        }

        public string Id { get; protected set; }
        public string FileName { get; protected set; }          // Ex: nfe_v4.00.xsd
        public string Version { get; protected set; }        // Ex: 4.00
        public string Namespace { get; protected set; }
        public byte[] Content { get; protected set; }      // XSD em texto
        public string Register { get; protected set; }
    }
}
