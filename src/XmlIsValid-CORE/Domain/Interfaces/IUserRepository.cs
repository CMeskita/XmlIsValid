

using XmlIsValid_CORE.Domain.Entities;

namespace XmlIsValid_CORE.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User> SaveAsync(User data);
        Task UpdateAsync(User data);
        Task<User> UpdateFirstAcessedAsync(User data);
        Task<bool> DeleteAsync(string id);
        Task<(List<User> items, int totalitems)> GetAllAsync(int pageindex, int pagesize);
        Task<User> GetUserByEmail(string email);
        Task<bool> ExistUserCount();
        Task<bool> EmailUserIsAcessed(string email, string establismentid);
    }
}
