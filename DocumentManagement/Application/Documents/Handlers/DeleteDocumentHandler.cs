using DocumentManagement.Application.Common.Exceptions;
using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Documents.Commands;
using DocumentManagement.Domain.Entities;
using MediatR;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class DeleteDocumentHandler : IRequestHandler<DeleteDocumentCommand>
    {
        private readonly IUnitOfWork _uow; private readonly ICurrentUser _current; private readonly IDocumentStorageService _storage;
        public DeleteDocumentHandler(IUnitOfWork uow, ICurrentUser current, IDocumentStorageService storage)
        { 
            _uow = uow;
            _current = current;
            _storage = storage; 
        }

        public async Task Handle(DeleteDocumentCommand r, CancellationToken ct) {
            var repo = _uow.Repository<Document>();
            var doc = await repo.GetByIdAsync(r.DocumentId, ct) ?? throw new NotFoundException(nameof(Document), r.DocumentId);
            if (doc.UploadedBy != _current.UserId) throw new ForbiddenException();

            
            await _storage.DeleteAsync(doc.FileName, ct);
            repo.Remove(doc);
            await _uow.SaveChangesAsync(ct);

            await _uow.Repository<AuditLog>().AddAsync(new AuditLog(
                                                                    action: "DELETE",
                                                                    entityType: "Document",
                                                                    entityId: r.DocumentId.ToString(),
                                                                    userId: _current.UserId,
                                                                    summary: doc.FileName
                                                                ), ct);
            await _uow.SaveChangesAsync(ct);
        }
    }
}
