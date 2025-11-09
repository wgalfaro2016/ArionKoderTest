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
            var q = _uow.Repository<Document>().Query();


            var qPublic = q.Where(d => d.AccessType == AccessType.Public);

            var qOwned = q.Where(d => d.UploadedBy == me);

   
            var qShared = from d in q
                          join s in _uow.Repository<DocumentShare>().Query() on d.DocumentId equals s.DocumentId
                          where s.UserId == me && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow)
                          select d;

            var all = qPublic.Union(qOwned).Union(qShared);

            if (!string.IsNullOrWhiteSpace(r.Tag))
                all = all.Where(d => d.Tags.Any(t => t.Tag!.TagName == r.Tag));

            return await all
                .OrderByDescending(d => d.CreatedDate).ThenByDescending(d => d.DocumentId)
                .Select(d => new DocumentListItemDto(
                    d.DocumentId, d.Title, d.Description, d.AccessType.ToString(),
                    d.FileName, d.SizeBytes, d.ContentType, d.UploadedBy,
                    d.CreatedDate, d.LastModifiedDate,
                    d.Tags.Select(t => t.Tag!.TagName).ToArray()))
                .ToListAsync(ct);
        }
    }
}
