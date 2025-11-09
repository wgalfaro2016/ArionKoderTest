using DocumentManagement.Application.Documents.Dtos;
using MediatR;

namespace DocumentManagement.Application.Documents.Queries
{
    public record GetAccessibleDocumentsQuery(string? Tag) : IRequest<IReadOnlyList<DocumentListItemDto>>;
}
