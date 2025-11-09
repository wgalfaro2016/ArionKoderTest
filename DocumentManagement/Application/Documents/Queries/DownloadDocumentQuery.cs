using DocumentManagement.Application.Documents.Dtos;
using MediatR;

namespace DocumentManagement.Application.Documents.Queries
{
    public record DownloadDocumentQuery(int DocumentId) : IRequest<DownloadResult>;
}
