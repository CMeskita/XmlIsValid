using XmlIsValid_CORE.Domain.Entities;
using XmlIsValid_CORE.Handler.Responses;

namespace XmlIsValid_CORE.Handler.Commands
{
    public class XsdCommand:Response
    {
        public string Name { get; set; }          // Ex: nfe_v4.00.xsd
        public string Version { get; set; }        // Ex: 4.00
        public string Namespace { get; set; }
        public byte[] Content { get; set; }      // XSD em texto


        public static implicit operator XmlSchemaDefinition(XsdCommand dto)
            => new XmlSchemaDefinition(dto.Name, dto.Version, dto.Namespace, dto.Content);
    }

    public class XsdCommandId: Response
    {
        public string Id { get; set; }
    }
    public class XsdCommandFile : ResponseResultin
    {
        public string Version { get; set; }
        public Stream Content { get; set; }
    }

}
