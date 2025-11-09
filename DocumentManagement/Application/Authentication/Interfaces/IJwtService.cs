namespace DocumentManagement.Application.Authentication.Interfaces
{
    public interface IJwtService
    {
        string CreateToken(string sub, string email, string role, DateTime expiresUtc);
    }
}
