namespace CRMApi.Dto
{
    public class CreateUserDto
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public Guid RoleId { get; set; }
    }
}
