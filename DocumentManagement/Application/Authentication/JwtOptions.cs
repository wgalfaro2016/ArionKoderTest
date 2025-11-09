namespace DocumentManagement.Application.Authentication
{
    public class JwtOptions
    {
        public string Secret { get; set; } = "";
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";
        public int ExpMinutes { get; set; } = 60;
    }
}
