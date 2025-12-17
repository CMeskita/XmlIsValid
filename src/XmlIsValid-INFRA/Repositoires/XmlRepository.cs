

using Microsoft.EntityFrameworkCore;
using XmlIsValid_CORE.Domain.Entities;
using XmlIsValid_CORE.Domain.Interfaces;
using XmlIsValid_INFRA.ContextDbs;

namespace XmlIsValid_INFRA.Repositoires
{
    public class XmlRepository:IXmlRepository
    {
        private readonly Context _context;

        public XmlRepository(Context context)
        {
            _context = context;
        }
        public async Task SaveAsync(XmlSchemaDefinition data)
        {
            _context.Entry(data).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }
        public Task<bool> DeleteAsync(string id)
        {
            _context.XmlSchemaDefinitions.RemoveRange(_context.XmlSchemaDefinitions.Where(x=>x.Id==id));
            return _context.SaveChangesAsync().ContinueWith(t => t.Result > 0);

        }
        public async Task<XmlSchemaDefinition> Get(string nome, string versao)
        {
            var xsd = await _context.XmlSchemaDefinitions
                .FirstOrDefaultAsync(x => x.FileName == nome && x.Version == versao);
            if (xsd == null)
                throw new InvalidOperationException("XSD não encontrado.");
            return xsd; 
        }
        public async Task<List<XmlSchemaDefinition>> ObterXsdsNfeAsync(string versao)
        {
            return await _context.XmlSchemaDefinitions
                .Where(x => x.FileName.Contains("nfe") &&
                            x.FileName.Contains(versao))
                .ToListAsync();
        }
    }
}
