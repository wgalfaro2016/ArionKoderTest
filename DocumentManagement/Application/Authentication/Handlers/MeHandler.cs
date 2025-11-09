using DocumentManagement.Application.Authentication.Queries;
using DocumentManagement.Domain.Enums;
using MediatR;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DocumentManagement.Application.Authentication.Handlers
{
    public  class MeHandler : IRequestHandler<MeQuery, UserDto?>
    {
        public Task<UserDto?> Handle(MeQuery req, CancellationToken ct)
        {
            var user = req.User;
            if (user?.Identity?.IsAuthenticated != true)
                return Task.FromResult<UserDto?>(null);

            var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
                      ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

            var email = user.FindFirstValue(JwtRegisteredClaimNames.Email)
                        ?? user.FindFirstValue(ClaimTypes.Email);

            var roleStr = user.FindFirstValue(ClaimTypes.Role);
            var name = user.Identity?.Name ?? email ?? sub ?? "Unknown";

            Enum.TryParse<UserRole>(roleStr, out var role);

            var dto = new UserDto(sub ?? string.Empty, email ?? string.Empty, role, name);
            return Task.FromResult<UserDto?>(dto);
        }
    }

}
