namespace DocumentManagement.Application.Common.Interfaces
{
    public interface IDocumentAccessService
    {
        Task<bool> IsOwnerAsync(int documentId, string userId, CancellationToken ct);
        Task<bool> CanReadAsync(int documentId, string userId, CancellationToken ct);
        Task<bool> CanWriteAsync(int documentId, string userId, CancellationToken ct);
    }
}
