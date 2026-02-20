namespace MvcLoginRegister.Models
{
    public class JwtToken
    {
        public string Secret { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}
