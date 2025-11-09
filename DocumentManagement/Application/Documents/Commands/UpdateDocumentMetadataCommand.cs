using DocumentManagement.Application.Documents.Dtos;
using MediatR;

namespace DocumentManagement.Application.Documents.Commands
{
    public record UpdateDocumentMetadataCommand(
    int DocumentId, string Title, string? Description, string[]? Tags) : IRequest<DocumentDto?>;
}
