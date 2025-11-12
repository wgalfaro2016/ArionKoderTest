using DocumentManagement.Application.Common.Exceptions;
using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Documents.Commands;
using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Domain.Entities;
using DocumentManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DocumentManagement.Application.Common.Mappings;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class UpdateDocumentMetadataHandler
        : IRequestHandler<UpdateDocumentMetadataCommand, DocumentDto?>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUser _current;

        public UpdateDocumentMetadataHandler(IUnitOfWork uow, ICurrentUser current) { _uow = uow; _current = current; }

        public async Task<DocumentDto?> Handle(UpdateDocumentMetadataCommand r, CancellationToken ct) {
       
                var repo = _uow.Repository<Document>();
                var doc = await repo.GetByIdAsync(r.DocumentId, ct);
                if (doc is null) return null;

                var me = _current.UserId!;
                var canWrite =
                    doc.UploadedBy == me ||
                    await _uow.Repository<DocumentShare>().Query()
                        .AnyAsync(s => s.DocumentId == r.DocumentId
                                       && s.UserId == me
                                       && s.AccessLevel == AccessLevel.Write
                                       && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow), ct);

                if (!canWrite) throw new ForbiddenException();


                doc.Rename(r.Title.Trim(), r.Description);


                var linkRepo = _uow.Repository<DocumentTag>();
                var tagRepo = _uow.Repository<Tag>();

                var existing = linkRepo.Query().Where(x => x.DocumentId == doc.DocumentId);
                foreach (var l in await existing.ToListAsync(ct))
                    linkRepo.Remove(l);

                if (r.Tags?.Length > 0) {
                    foreach (var n in r.Tags
                        .Select(t => t.Trim())
                        .Where(t => t.Length > 0)
                        .Distinct(StringComparer.OrdinalIgnoreCase)) {
                        var tag = await tagRepo.Query()
                            .FirstOrDefaultAsync(x => x.TagName == n, ct);

                        if (tag is null) {
                            tag = new Tag(n);
                            await tagRepo.AddAsync(tag, ct);
                            await _uow.SaveChangesAsync(ct);
                        }

                        await linkRepo.AddAsync(new DocumentTag(doc.DocumentId, tag.TagId, me),
                                                ct);
                    }
                }

                await _uow.SaveChangesAsync(ct);


                await _uow.Repository<AuditLog>().AddAsync(new AuditLog(
                    action: "UPDATE_METADATA",
                    entityType: "Document",
                    entityId: r.DocumentId.ToString(),
                    userId: _current.UserId,
                    summary: doc.FileName
                ), ct);
                await _uow.SaveChangesAsync(ct);

                return await DocumentMapping.MapToDto(doc.DocumentId, _uow, ct);
            
        }
    }
}
