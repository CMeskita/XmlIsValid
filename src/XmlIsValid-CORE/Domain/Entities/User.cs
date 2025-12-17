
namespace XmlIsValid_CORE.Domain.Entities
{
    public class User
    {
        public User(string email, string passwordHash)
        {
            Id = new Guid().ToString().ToUpper();
            Email = email;
            PasswordHash = passwordHash;
        }

        public string Id { get; protected set; }
        public string Email { get; protected set; } = null!;
        public string PasswordHash { get; protected set; } = null!;
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    }
}
