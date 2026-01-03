namespace CRMApi.Dto
{
    public class UpdateUserDto
    {
        public string Name { get; set; }
        public Guid RoleId { get; set; }
    }

    public class UpdateUserStatusDto
    {
        public bool IsActive { get; set; }
    }

}
