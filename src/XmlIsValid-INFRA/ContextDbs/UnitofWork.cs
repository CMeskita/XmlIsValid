using Microsoft.EntityFrameworkCore.Storage;
using XmlIsValid_CORE.Domain.Interfaces;
using XmlIsValid_INFRA.Repositoires;

namespace XmlIsValid_INFRA.ContextDbs
{
    public class UnitofWork : IUnitofWork
    {
        private readonly Context _context;
        private IDbContextTransaction _transaction;
        private IXmlRepository? _xmlRepository;
        private IUserRepository? _userRepository;

        public UnitofWork(Context context)
        {
            _context = context;
        
        }

        public IXmlRepository XmlRepository => _xmlRepository ??= new XmlRepository(_context);

        public IUserRepository UserRepository => _userRepository??= new UserRepository(_context);

        public void BeginTransaction()
        {
            _transaction = _context.Database.BeginTransaction();
        }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void CommitTransaction()
        {
            _transaction.Commit();
        }

        public void Rollback()
        {
            _transaction.Rollback();
        }
        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
