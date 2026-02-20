namespace MvcLoginRegister.Dtos
{
    public class UserResponseDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public int Age { get; set; }
        public string Role { get; set; }
        public string? ManagerName { get; set; }
    }
}
