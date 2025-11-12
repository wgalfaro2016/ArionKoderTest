using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Application.Documents.Queries;
using DocumentManagement.Domain.Entities;
using DocumentManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class GetAccessibleDocumentsHandler :
     IRequestHandler<GetAccessibleDocumentsQuery, IReadOnlyList<DocumentListItemDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUser _current;

        public GetAccessibleDocumentsHandler(IUnitOfWork uow, ICurrentUser current) { _uow = uow; _current = current; }

        public async Task<IReadOnlyList<DocumentListItemDto>> Handle(GetAccessibleDocumentsQuery r, CancellationToken ct) {
            var me = _current.UserId!;
            var docs = _uow.Repository<Document>().Query();
            var shares = _uow.Repository<DocumentShare>().Query();

            
            var publicIds = docs.Where(d => d.AccessType == AccessType.Public).Select(d => d.DocumentId);
            var ownedIds = docs.Where(d => d.UploadedBy == me).Select(d => d.DocumentId);
            var sharedIds = shares.Where(s => s.UserId == me && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow))
                                  .Select(s => s.DocumentId);

            var ids = await publicIds.Concat(ownedIds).Concat(sharedIds).Distinct().ToListAsync(ct);
            if (ids.Count == 0) return Array.Empty<DocumentListItemDto>();

            
            IQueryable<Document> all = _uow.Repository<Document>().Query()
            .Where(d => ids.Contains(d.DocumentId))
            .Include(d => d.Tags)
            .ThenInclude(dt => dt.Tag);

            if (!string.IsNullOrWhiteSpace(r.Tag)) {
                all = all.Where(d => d.Tags.Any(t => t.Tag != null && t.Tag.TagName == r.Tag));
            }

            var result = await all
                .OrderByDescending(d => d.CreatedDate)
                .ThenByDescending(d => d.DocumentId)
                .Select(d => new DocumentListItemDto(
                    d.DocumentId, d.Title, d.Description, d.AccessType.ToString(),
                    d.FileName, d.SizeBytes, d.ContentType, d.UploadedBy,
                    d.CreatedDate, d.LastModifiedDate,
                    d.Tags.Where(t => t.Tag != null).Select(t => t.Tag.TagName).ToArray()))
                .ToListAsync(ct);

            return result;
        }

    }
}
