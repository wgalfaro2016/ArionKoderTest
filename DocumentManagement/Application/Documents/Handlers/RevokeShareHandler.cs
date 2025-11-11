using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Documents.Commands;
using DocumentManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class RevokeShareHandler :IRequestHandler<RevokeShareCommand, Unit>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUser _current;
        private readonly IDocumentAccessService _access;

        public RevokeShareHandler(IUnitOfWork uow, ICurrentUser current, IDocumentAccessService access) {
            _uow = uow;
            _current = current;
            _access = access;
        }

        public async Task<Unit> Handle(RevokeShareCommand r, CancellationToken ct) {
            var me = _current.UserId!;
            if (!await _access.IsOwnerAsync(r.DocumentId, me, ct))
                throw new UnauthorizedAccessException("Only the owner can revoke shared access.");

            var now = DateTime.UtcNow;
            var shareRepo = _uow.Repository<DocumentShare>();

            var actives = await shareRepo.Query()
                .Where(s => s.DocumentId == r.DocumentId &&
                            s.UserId == r.UserId &&
                            (s.ExpiresAt == null || s.ExpiresAt > now))
                .ToListAsync(ct);

            if (actives.Count == 0)
                return Unit.Value; 

            foreach (var s in actives)
                s.RevokeNow();

            
            await _uow.Repository<AuditLog>().AddAsync(new AuditLog(
                action: "UNSHARE",
                entityType: "Document",
                entityId: r.DocumentId.ToString(),
                userId: me,
                summary: r.UserId
            ), ct);

            await _uow.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
