using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Common.Mappings;
using DocumentManagement.Application.Common.Models;
using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Domain.Entities;
using DocumentManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;

namespace DocumentManagement.Application.Documents.Queries.SearchDocuments
{
    public class SearchDocumentsHandler
        : IRequestHandler<SearchDocumentsQuery, PagedResult<DocumentListItemDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUser _current;

        public SearchDocumentsHandler(IUnitOfWork uow, ICurrentUser current)
            => (_uow, _current) = (uow, current);

        public async Task<PagedResult<DocumentListItemDto>> Handle(
    SearchDocumentsQuery request,
    CancellationToken ct) {
            var userId = _current.UserId!;
            var searchTerm = (request.Query ?? string.Empty).Trim();

            var docs = _uow.Repository<Document>().Query();
            var now = DateTime.UtcNow;

       
            var accessible =
                docs.Where(d =>
                    d.AccessType == AccessType.Public ||
                    d.UploadedBy == userId ||
                    _uow.Repository<DocumentShare>().Query()
                        .Any(s => s.DocumentId == d.DocumentId &&
                                  s.UserId == userId &&
                                  (s.ExpiresAt == null || s.ExpiresAt > now)));

           
            if (!string.IsNullOrWhiteSpace(searchTerm)) {
                var tagQuery =
                    from d in accessible
                    join dt in _uow.Repository<DocumentTag>().Query() on d.DocumentId equals dt.DocumentId
                    join t in _uow.Repository<Tag>().Query() on dt.TagId equals t.TagId
                    where EF.Functions.Like(t.TagName, $"%{searchTerm}%")
                    select d;

                var textQuery =
                    from d in accessible
                    where EF.Functions.Like(d.Title, $"%{searchTerm}%")
                       || EF.Functions.Like(d.Description, $"%{searchTerm}%")
                       || EF.Functions.Like(d.ContentType, $"%{searchTerm}%")
                    select d;

                accessible = textQuery.Union(tagQuery);
            }

    
            var ranked =
                from d in accessible
                let score =
                    (EF.Functions.Like(d.Title, $"{searchTerm}") ? 100 : 0) +
                    (EF.Functions.Like(d.Title, $"{searchTerm}%") ? 80 : 0) +
                    (EF.Functions.Like(d.Title, $"%{searchTerm}%") ? 60 : 0) +
                    (EF.Functions.Like(d.Description, $"%{searchTerm}%") ? 30 : 0) +
                    (EF.Functions.Like(d.ContentType, $"%{searchTerm}%") ? 10 : 0) +
                    (
                        _uow.Repository<DocumentTag>().Query()
                            .Where(dt => dt.DocumentId == d.DocumentId)
                            .Join(_uow.Repository<Tag>().Query(), dt => dt.TagId, t => t.TagId, (dt, t) => t)
                            .Any(t => EF.Functions.Like(t.TagName, $"%{searchTerm}%"))
                        ? 40 : 0
                    )
                select new { Doc = d, Score = score };

            var total = await ranked.CountAsync(ct);

   
            var docsPage = await ranked
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.Doc.DocumentId)
                .Select(x => x.Doc)
                .AsNoTracking()
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(d => new {
                    d.DocumentId,
                    d.Title,
                    d.Description,
                    AccessType = d.AccessType.ToString(),
                    d.FileName,
                    d.SizeBytes,
                    d.ContentType,
                    d.UploadedBy,
                    d.CreatedDate,
                    d.LastModifiedDate
                })
                .ToListAsync(ct);


            var ids = docsPage.Select(d => d.DocumentId).ToList();

            var tagLookup = await _uow.Repository<DocumentTag>().Query()
                .Where(dt => ids.Contains(dt.DocumentId))
                .Join(_uow.Repository<Tag>().Query(),
                      dt => dt.TagId,
                      t => t.TagId,
                      (dt, t) => new { dt.DocumentId, t.TagName })
                .AsNoTracking()
                .GroupBy(x => x.DocumentId)
                .ToDictionaryAsync(g => g.Key, g => g.Select(x => x.TagName).ToArray(), ct);

       
            var items = docsPage.Select(d => new DocumentListItemDto(
                    d.DocumentId,
                    d.Title,
                    d.Description,
                    d.AccessType,
                    d.FileName,
                    d.SizeBytes,
                    d.ContentType,
                    d.UploadedBy,
                    d.CreatedDate,
                    d.LastModifiedDate,
                    tagLookup.TryGetValue(d.DocumentId, out var tags) ? tags : Array.Empty<string>()
                ))
                .ToList();

            return new PagedResult<DocumentListItemDto>(items, total, request.Page, request.PageSize);
        }

    }
}
