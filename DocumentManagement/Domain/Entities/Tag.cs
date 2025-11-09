namespace DocumentManagement.Domain.Entities
{
    public class Tag
    {
        public int TagId { get; private set; }
        public string TagName { get; private set; } = default!;

        public IReadOnlyCollection<DocumentTag> Documents => _documents.AsReadOnly();
        private readonly List<DocumentTag> _documents = new();

        private Tag() { }

        public Tag(string tagName) {
            TagName = tagName;
        }
    }
}
