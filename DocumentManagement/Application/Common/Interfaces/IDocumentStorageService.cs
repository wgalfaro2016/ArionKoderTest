namespace DocumentManagement.Application.Common.Interfaces
{
    public interface IDocumentStorageService
    {
        Task SaveAsync(string fileName, Stream content, CancellationToken ct = default);
        Task<Stream> GetAsync(string fileName, CancellationToken ct = default);
        Task DeleteAsync(string fileName, CancellationToken ct = default);
        Task<bool> ExistsAsync(string fileName, CancellationToken ct = default);
    }
}
