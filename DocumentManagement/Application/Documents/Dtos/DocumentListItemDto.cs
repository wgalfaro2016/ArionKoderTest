namespace DocumentManagement.Application.Documents.Dtos
{
    public record DocumentListItemDto(
    int DocumentId, string Title, string? Description, string AccessType,
    string FileName, long SizeBytes, string ContentType,
    string UploadedBy, DateTime CreatedDate, DateTime LastModifiedDate,
    string[] Tags);
}
