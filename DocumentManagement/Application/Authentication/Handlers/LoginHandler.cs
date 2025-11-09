using DocumentManagement.Application.Authentication.Commands;
using DocumentManagement.Application.Authentication.Interfaces;
using MediatR;

namespace DocumentManagement.Application.Authentication.Handlers
{

    public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly ITokenService _tokens;
        public LoginHandler(ITokenService tokens) => _tokens = tokens;

        public Task<LoginResponse> Handle(LoginCommand req, CancellationToken ct)
        {
            var user = MockUsers.Find(req.Email, req.Password);
            if (user is null) throw new UnauthorizedAccessException("Invalid credentials");

            var dto = new UserDto(user.Value.Sub, user.Value.Email, user.Value.Role, user.Value.Name);
            var jwt = _tokens.Create(dto.Sub, dto.Email, dto.Role.ToString());

            return Task.FromResult(new LoginResponse(jwt, dto));
        }
    }

}
