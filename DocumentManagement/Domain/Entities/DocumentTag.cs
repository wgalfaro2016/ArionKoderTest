namespace DocumentManagement.Domain.Entities
{
    public class DocumentTag
    {

        public int DocumentId { get; private set; }
        public int TagId { get; private set; }

        public string? AddedBy { get; private set; }
        public DateTime AddedAt { get; private set; }

        public Document? Document { get; private set; }
        public Tag? Tag { get; private set; }

        private DocumentTag() { }

        public DocumentTag(int documentId, int tagId, string? addedBy, DateTime? addedAtUtc = null) {
            DocumentId = documentId;
            TagId = tagId;
            AddedBy = addedBy;
            AddedAt = addedAtUtc ?? DateTime.UtcNow;
        }
    }
}
