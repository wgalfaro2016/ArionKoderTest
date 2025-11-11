using DocumentManagement.Domain.Enums;
using MediatR;

namespace DocumentManagement.Application.Documents.Commands
{
    public record ShareDocumentCommand(
      int DocumentId,
      string UserId,
      AccessLevel AccessLevel,
      DateTime? ExpiresAtUtc
  ) : IRequest<Unit>;
}
