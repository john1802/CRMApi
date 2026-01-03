namespace CRMApi.Dto
{
    public class CreateRoleDto
    {
        public string Name { get; set; }
        public Dictionary<string, object>? Metadata { get; set; }
    }
}
