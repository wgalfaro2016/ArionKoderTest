using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Documents.Commands;
using DocumentManagement.Domain.Entities;
using DocumentManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class ShareDocumentHandler: IRequestHandler<ShareDocumentCommand, Unit>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUser _current;
        private readonly IDocumentAccessService _access;

        public ShareDocumentHandler(IUnitOfWork uow, ICurrentUser current, IDocumentAccessService access) {
            _uow = uow;
            _current = current;
            _access = access;
        }

        public async Task<Unit> Handle(ShareDocumentCommand r, CancellationToken ct) {
            var me = _current.UserId!;
            if (!await _access.IsOwnerAsync(r.DocumentId, me, ct))
                throw new UnauthorizedAccessException("Only the owner can share this document.");

            var docRepo = _uow.Repository<Document>();
            var doc = await docRepo.GetByIdAsync(r.DocumentId, ct)
                      ?? throw new KeyNotFoundException("Document not found.");

            if (doc.AccessType != AccessType.Restricted)
                doc.ChangeAccess(AccessType.Restricted);

            var shareRepo = _uow.Repository<DocumentShare>();
            var now = DateTime.UtcNow;

            
            var actives = await shareRepo.Query()
                .Where(s => s.DocumentId == r.DocumentId &&
                            s.UserId == r.UserId &&
                            (s.ExpiresAt == null || s.ExpiresAt > now))
                .ToListAsync(ct);

            foreach (var s in actives)
                s.RevokeNow();

            var share = new DocumentShare(r.DocumentId, r.UserId, r.AccessLevel, me, r.ExpiresAtUtc);
            await shareRepo.AddAsync(share, ct);

            
            await _uow.Repository<AuditLog>().AddAsync(new AuditLog(
                action: "SHARE",
                entityType: "Document",
                entityId: r.DocumentId.ToString(),
                userId: me,
                summary: $"{r.UserId} -> {r.AccessLevel} exp:{r.ExpiresAtUtc:O}"
            ), ct);

            await _uow.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
