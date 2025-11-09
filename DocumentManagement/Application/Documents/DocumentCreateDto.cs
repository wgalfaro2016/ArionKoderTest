namespace DocumentManagement.Application.Documents
{
    public record DocumentCreateDto(
    string Title, string? Description, string AccessType,
    string FileName, string ContentType, long SizeBytes);
}
