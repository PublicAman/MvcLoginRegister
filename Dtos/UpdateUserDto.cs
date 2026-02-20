namespace MvcLoginRegister.Dtos
{
    public class UpdateUserDto
    {
        public string FullName { get; set; }
        public string City { get; set; }
        public int Age { get; set; }
        public string? ManagerId { get; set; }
    }
}
