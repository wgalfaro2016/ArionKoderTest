using DocumentManagement.Application.Documents.Dtos;
using MediatR;

namespace DocumentManagement.Application.Documents.Queries
{
    public record GetDocumentDetailsQuery(int DocumentId) : IRequest<DocumentDto?>;
}
