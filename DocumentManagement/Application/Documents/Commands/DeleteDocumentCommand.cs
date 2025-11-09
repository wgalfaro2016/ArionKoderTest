using MediatR;

namespace DocumentManagement.Application.Documents.Commands
{
    public record DeleteDocumentCommand(int DocumentId) : IRequest;
}
