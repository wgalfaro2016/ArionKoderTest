using DocumentManagement.Domain.Enums;

namespace DocumentManagement.Application.Authentication
{
    public record LoginRequest(string Email, string Password);
    public record UserDto(string Sub, string Email, UserRole Role, string Name);
    public record LoginResponse(string Token, UserDto User);
}
