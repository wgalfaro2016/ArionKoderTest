using DocumentManagement.Domain.Enums;

namespace DocumentManagement.Domain.Entities
{
    public class DocumentShare
    {
        public int ShareId { get; private set; }

        public int DocumentId { get; private set; }
        public string UserId { get; private set; } = default!;
        public AccessLevel AccessLevel { get; private set; } = AccessLevel.Read;

        public DateTime? ExpiresAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string CreatedBy { get; private set; } = default!;

        public Document? Document { get; private set; }

        private DocumentShare() { }

        public DocumentShare(int documentId, string userId, AccessLevel level, string createdBy, DateTime? expiresAtUtc = null) {
            DocumentId = documentId;
            UserId = userId;
            AccessLevel = level;
            CreatedBy = createdBy;
            ExpiresAt = expiresAtUtc;
            CreatedAt = DateTime.UtcNow;
        }

        public void ChangeLevel(AccessLevel newLevel) => AccessLevel = newLevel;
        public void UpdateExpiration(DateTime? newExpiresUtc) => ExpiresAt = newExpiresUtc;
    }
}
