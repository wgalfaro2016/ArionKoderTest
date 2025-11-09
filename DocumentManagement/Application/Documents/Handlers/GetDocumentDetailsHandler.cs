using DocumentManagement.Application.Common.Exceptions;
using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Application.Documents.Queries;
using DocumentManagement.Domain.Entities;
using DocumentManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class GetDocumentDetailsHandler : IRequestHandler<GetDocumentDetailsQuery, DocumentDto?>
    {
        private readonly IUnitOfWork _uow; private readonly ICurrentUser _current;
        public GetDocumentDetailsHandler(IUnitOfWork uow, ICurrentUser current) { _uow = uow; _current = current; }

        public async Task<DocumentDto?> Handle(GetDocumentDetailsQuery r, CancellationToken ct) {
            var me = _current.UserId!;
            var d = await _uow.Repository<Document>().Query()
                .Where(x => x.DocumentId == r.DocumentId)
                .Select(x => new
                {
                    Doc = x,
                    Tags = x.Tags.Select(t => t.Tag!.TagName).ToArray(),
                    IsPublic = x.AccessType == AccessType.Public, 
                    IsOwner = x.UploadedBy == me,
                    IsShared = _uow.Repository<DocumentShare>().Query()
                        .Any(s => s.DocumentId == x.DocumentId &&
                                  s.UserId == me &&
                                  (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow))
                })
                .FirstOrDefaultAsync(ct);

            if (d is null) return null;
            if (!(d.IsPublic || d.IsOwner || d.IsShared)) throw new ForbiddenException();

            return new DocumentDto(d.Doc.DocumentId,
                                   d.Doc.Title,
                                   d.Doc.Description,
                                   d.Doc.AccessType.ToString(),
                                   d.Doc.FileName,
                                   d.Doc.SizeBytes,
                                   d.Doc.ContentType,
                                   d.Doc.UploadedBy,
                                   d.Doc.CreatedDate,
                                   d.Doc.LastModifiedDate,
                                   d.Tags);
        }
    }
}
