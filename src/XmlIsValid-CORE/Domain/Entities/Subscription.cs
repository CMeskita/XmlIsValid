
namespace XmlIsValid_CORE.Domain.Entities
{
    public class Subscription
    {
        public Subscription(string userId, string providerSubscriptionId, bool active)
        {
            Id = new Guid().ToString().ToUpper();
            UserId = userId;
            ProviderSubscriptionId = providerSubscriptionId;
            Active = active;
        }

        public string Id { get; protected set; }
        public string UserId { get; protected set; }
        public string ProviderSubscriptionId { get; protected set; } = null!;
        public bool Active { get; protected set; }
    }
}
