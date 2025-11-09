namespace DocumentManagement.Domain.Entities
{
    public class AuditLog
    {
        public long LogId { get; private set; }

        public DateTime OccurredAt { get; private set; }
        public string? UserId { get; private set; }

        public string Action { get; private set; } = default!;

        public string EntityType { get; private set; } = default!;

        public string EntityId { get; private set; } = default!;

        public string? Summary { get; private set; }
        public string? IpAddress { get; private set; }
        public string? UserAgent { get; private set; }
        private AuditLog() { }

        public AuditLog(string action, string entityType, string entityId, string? userId = null,
                        string? summary = null, string? ip = null, string? userAgent = null,
                        DateTime? occurredUtc = null) {
            Action = action; 
            EntityType = entityType;
            EntityId = entityId;
            UserId = userId;
            Summary = summary;
            IpAddress = ip;
            UserAgent = userAgent;
            OccurredAt = occurredUtc ?? DateTime.UtcNow;

        }
    }
}
