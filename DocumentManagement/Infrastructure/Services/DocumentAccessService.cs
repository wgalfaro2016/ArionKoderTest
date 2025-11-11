using DocumentManagement.Application;
using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Domain.Entities;
using DocumentManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Infrastructure.Services
{
    public class DocumentAccessService: IDocumentAccessService
    {
        private readonly IUnitOfWork _uow;
        public DocumentAccessService(IUnitOfWork uow) => _uow = uow;

        public async Task<bool> IsOwnerAsync(int documentId, string userId, CancellationToken ct) =>
            await _uow.Repository<Document>().Query()
                .AnyAsync(d => d.DocumentId == documentId && d.UploadedBy == userId, ct);

        public async Task<bool> CanReadAsync(int documentId, string userId, CancellationToken ct) {
            var doc = await _uow.Repository<Document>().Query()
                .Where(d => d.DocumentId == documentId)
                .Select(d => new { d.AccessType, d.UploadedBy })
                .FirstOrDefaultAsync(ct);

            if (doc is null) return false;
            if (doc.UploadedBy == userId) return true;
            if (doc.AccessType == AccessType.Public) return true;

            if (doc.AccessType == AccessType.Restricted) {
                var now = DateTime.UtcNow;
                return await _uow.Repository<DocumentShare>().Query()
                    .AnyAsync(s => s.DocumentId == documentId
                                   && s.UserId == userId
                                   && (s.ExpiresAt == null || s.ExpiresAt > now), ct);
            }
            return false; 
        }

        public async Task<bool> CanWriteAsync(int documentId, string userId, CancellationToken ct) {
            if (await IsOwnerAsync(documentId, userId, ct)) return true;

            var now = DateTime.UtcNow;
            return await _uow.Repository<DocumentShare>().Query()
                .AnyAsync(s => s.DocumentId == documentId
                               && s.UserId == userId
                               && s.AccessLevel == AccessLevel.Write
                               && (s.ExpiresAt == null || s.ExpiresAt > now), ct);
        }
    }
}
