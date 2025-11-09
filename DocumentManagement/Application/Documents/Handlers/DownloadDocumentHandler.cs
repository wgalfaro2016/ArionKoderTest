using DocumentManagement.Application.Common.Exceptions;
using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Application.Documents.Dtos;
using DocumentManagement.Application.Documents.Queries;
using DocumentManagement.Domain.Entities;
using MediatR;

namespace DocumentManagement.Application.Documents.Handlers
{
    public class DownloadDocumentHandler : IRequestHandler<DownloadDocumentQuery, DownloadResult>
    {
        private readonly IUnitOfWork _uow; private readonly ICurrentUser _current; private readonly IDocumentStorageService _storage;
        public DownloadDocumentHandler(IUnitOfWork uow, ICurrentUser current, IDocumentStorageService storage) { _uow = uow; _current = current; _storage = storage; }

        public async Task<DownloadResult> Handle(DownloadDocumentQuery r, CancellationToken ct) {
            var dto = await new GetDocumentDetailsHandler(_uow, _current).Handle(
                          new GetDocumentDetailsQuery(r.DocumentId), ct)
                      ??  throw new NotFoundException(nameof(Document), r.DocumentId); ;

            var stream = await _storage.GetAsync(dto.FileName, ct);
            return new DownloadResult(stream, dto.ContentType, dto.FileName);
        }
    }
}
