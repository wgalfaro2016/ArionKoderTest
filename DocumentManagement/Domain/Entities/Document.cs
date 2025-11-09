using DocumentManagement.Domain.Enums;

namespace DocumentManagement.Domain.Entities
{
    public class Document
    {
        public int DocumentId { get; private set; }

        public string Title { get; private set; } = default!;
        public string? Description { get; private set; }

        public AccessType AccessType { get; private set; } = AccessType.Private;

        public string FileName { get; private set; } = default!;
        public string ContentType { get; private set; } = default!;
        public long SizeBytes { get; private set; }

        public string UploadedBy { get; private set; } = default!;
        public DateTime CreatedDate { get; private set; }
        public DateTime LastModifiedDate { get; private set; }

        public IReadOnlyCollection<DocumentTag> Tags => _tags.AsReadOnly();
        private readonly List<DocumentTag> _tags = new();

        public IReadOnlyCollection<DocumentShare> Shares => _shares.AsReadOnly();
        private readonly List<DocumentShare> _shares = new();

        private Document() { } 

        public Document(
            string title,
            string? description,
            AccessType accessType,
            string fileName,
            string contentType,
            long sizeBytes,
            string uploadedBy,
            DateTime? createdUtc = null) {
            Title = title;
            Description = description;
            AccessType = accessType;
            FileName = fileName;
            ContentType = contentType;
            SizeBytes = sizeBytes;
            UploadedBy = uploadedBy;
            CreatedDate = createdUtc ?? DateTime.UtcNow;
            LastModifiedDate = CreatedDate;
            Guard();
        }

        public void Rename(string newTitle, string? newDescription = null) {
            Title = newTitle;
            Description = newDescription ?? Description;
            Touch();
            Guard();
        }

        public void ChangeAccess(AccessType newAccess) {
            AccessType = newAccess;
            Touch();
        }

        public void SetFileMeta(string fileName, string contentType, long sizeBytes) {
            FileName = fileName;
            ContentType = contentType;
            SizeBytes = sizeBytes;
            Touch();
            Guard();
        }

        public void Touch() => LastModifiedDate = DateTime.UtcNow;

        private void Guard() {
            if (string.IsNullOrWhiteSpace(Title))
                throw new ArgumentException("Title is required.", nameof(Title));
            if (string.IsNullOrWhiteSpace(FileName))
                throw new ArgumentException("FileName is required.", nameof(FileName));
            if (string.IsNullOrWhiteSpace(ContentType))
                throw new ArgumentException("ContentType is required.", nameof(ContentType));
            if (SizeBytes < 0 || SizeBytes > 10 * 1024 * 1024) 
                throw new ArgumentOutOfRangeException(nameof(SizeBytes), "Invalid file size.");
            if (string.IsNullOrWhiteSpace(UploadedBy))
                throw new ArgumentException("UploadedBy is required.", nameof(UploadedBy));
        }
    }
}
