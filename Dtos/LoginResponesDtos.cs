namespace MvcLoginRegister.Dtos
{
    public class LoginResponesDtos
    {
        public User User { get; set; }
        public string Token { get; set; }
    }
    public class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
    }
}
