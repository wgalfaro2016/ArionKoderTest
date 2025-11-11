using DocumentManagement.Application.Common.Models;
using DocumentManagement.Application.Documents.Dtos;
using MediatR;

namespace DocumentManagement.Application.Documents.Queries
{
    public record SearchDocumentsQuery(string Query, int Page, int PageSize)
      : IRequest<PagedResult<DocumentListItemDto>>;
}
