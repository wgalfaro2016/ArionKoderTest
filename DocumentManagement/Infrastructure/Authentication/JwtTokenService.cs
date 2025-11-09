using DocumentManagement.Application.Authentication.Interfaces;
using DocumentManagement.Application.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DocumentManagement.Infrastructure.Authentication
{
    public class JwtTokenService : ITokenService
    {
        private readonly JwtOptions _opt;
        private readonly SigningCredentials _creds;

        public JwtTokenService(IOptions<JwtOptions> opt) {
            _opt = opt.Value;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Secret));
            _creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        }

        public string Create(string sub, string email, string role) {
            var now = DateTime.UtcNow;
            var exp = now.AddMinutes(_opt.ExpMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, sub),         
                new(JwtRegisteredClaimNames.Email, email),     
                new(ClaimTypes.Role, role),                  
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _opt.Issuer,
                audience: _opt.Audience,
                claims: claims,
                notBefore: now,
                expires: exp,
                signingCredentials: _creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
