namespace DocumentManagement.Application.Documents.Dtos
{
    public record DownloadResult(Stream Stream, string ContentType, string FileName);
}
