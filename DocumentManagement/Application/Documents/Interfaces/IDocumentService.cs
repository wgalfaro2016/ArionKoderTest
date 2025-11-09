namespace DocumentManagement.Application.Documents.Interfaces
{
    public interface IDocumentService
    {
        Task<int> CreateAsync(DocumentCreateDto dto, string uploadedBy, CancellationToken ct);
        Task<IReadOnlyList<DocumentVm>> SearchAsync(string? q, int page, int size, CancellationToken ct);
    }
}
