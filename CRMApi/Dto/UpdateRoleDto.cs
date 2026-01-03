namespace CRMApi.Dto
{
    public class UpdateRoleDto
    {
        public string Name { get; set; }
        public Dictionary<string, object>? Metadata { get; set; }
    }
}
