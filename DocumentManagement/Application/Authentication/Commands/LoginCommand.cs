using MediatR;

namespace DocumentManagement.Application.Authentication.Commands
{
    public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
}
