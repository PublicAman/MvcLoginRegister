namespace MvcLoginRegister.Dtos
{
    public class UserListDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public string? ManagerName { get; set; }
    }
}
