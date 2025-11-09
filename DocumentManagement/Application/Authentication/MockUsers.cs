using DocumentManagement.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace DocumentManagement.Application.Authentication
{
    public static class MockUsers
    {
        public static readonly List<(string Sub,string Email, string Password, UserRole Role, string Name)> Users = new()
        {
            ("u-001","admin@company.com", "Admin@123", UserRole.Admin, "Wilmar Admin"),
            ("u-002","wilmar@company.com",  "123456", UserRole.Viewer,  "Wilmar Viewer"),
            ("u-003","Juan@company.com",  "baba", UserRole.Manager,  "Juan Manager"),
            ("u-004","Maria@company.com",  "123456789", UserRole.Contributor,  "Maria Contributor")
        };

        public static (string Sub,string Email, string Password, UserRole Role, string Name)? Find(string email, string password)
            => Users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.Password == password);
    }
}

