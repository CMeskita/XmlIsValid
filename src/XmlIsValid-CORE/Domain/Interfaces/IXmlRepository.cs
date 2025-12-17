using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XmlIsValid_CORE.Domain.Entities;

namespace XmlIsValid_CORE.Domain.Interfaces
{
    public interface IXmlRepository
    {
        Task SaveAsync(XmlSchemaDefinition data);
        Task<bool> DeleteAsync(string id);
        Task<XmlSchemaDefinition> Get(string nome, string versao);
        Task<List<XmlSchemaDefinition>> ObterXsdsNfeAsync(string versao);
    }
}
