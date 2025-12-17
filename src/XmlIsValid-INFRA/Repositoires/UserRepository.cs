
using XmlIsValid_CORE.Domain.Entities;
using XmlIsValid_CORE.Domain.Interfaces;
using XmlIsValid_INFRA.ContextDbs;

namespace XmlIsValid_INFRA.Repositoires
{
    public class UserRepository:IUserRepository
    {
        private readonly Context _context;

        public UserRepository(Context context)
        {
            _context = context;
        }

        public Task<bool> DeleteAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> EmailUserIsAcessed(string email, string establismentid)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistUserCount()
        {
            throw new NotImplementedException();
        }

        public Task<(List<User> items, int totalitems)> GetAllAsync(int pageindex, int pagesize)
        {
            throw new NotImplementedException();
        }

        public Task<User> GetUserByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public Task<User> SaveAsync(User data)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(User data)
        {
            throw new NotImplementedException();
        }

        public Task<User> UpdateFirstAcessedAsync(User data)
        {
            throw new NotImplementedException();
        }
    }
}
