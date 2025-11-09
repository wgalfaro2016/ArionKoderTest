using DocumentManagement.Application.Common.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace DocumentManagement.Infrastructure.Identity
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _http;

        public CurrentUser(IHttpContextAccessor http) => _http = http;

        public bool IsAuthenticated => _http.HttpContext?.User?.Identity?.IsAuthenticated == true;

        public string? UserId =>
            User?.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public string? Email =>
            User?.FindFirstValue(JwtRegisteredClaimNames.Email) ??
            User?.FindFirstValue(ClaimTypes.Email);

        public IReadOnlyList<string> Roles =>
            User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray() ?? Array.Empty<string>();

        public bool IsInRole(string role) => Roles.Contains(role, StringComparer.OrdinalIgnoreCase);

        private ClaimsPrincipal? User => _http.HttpContext?.User;
    }
}
