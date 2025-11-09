using MediatR;
using System.Security.Claims;

namespace DocumentManagement.Application.Authentication.Queries
{
    public record MeQuery(ClaimsPrincipal User) : IRequest<UserDto?>;
}
