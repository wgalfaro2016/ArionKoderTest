namespace DocumentManagement.Application.Documents
{
    public record DocumentVm(
    int DocumentId, string Title, string AccessType,
    string FileName, string ContentType, long SizeBytes, DateTime CreatedDate);
}
