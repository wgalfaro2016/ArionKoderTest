namespace DocumentManagement.Application.Authentication.Interfaces
{
    public interface ITokenService
    {
        string Create(string sub, string email, string role);
    }
}
