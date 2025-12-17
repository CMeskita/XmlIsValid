
namespace XmlIsValid_CORE.Domain.Entities
{
    public class ValidationLog
    {
        public ValidationLog(string? userId, string requestedAt, string fileName, bool valid, string? message)
        {
            Id = new Guid().ToString().ToUpper();
            UserId = userId;
            RequestedAt = DateTime.UtcNow.ToString("dd-MM-yyyy");
            FileName = fileName;
            Valid = valid;
            Message = message;
        }

        public string Id { get; protected set; }
        public string? UserId { get; protected set; }
        public string RequestedAt { get; protected set; }
        public string FileName { get; protected set; } = null!;
        public bool Valid { get; protected set; }
        public string? Message { get; protected set; }
    }
}
