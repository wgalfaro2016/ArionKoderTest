using MediatR;

namespace DocumentManagement.Application.Documents.Commands
{
    public record RevokeShareCommand(
       int DocumentId,
       string UserId
   ) : IRequest<Unit>;
}
