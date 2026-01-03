namespace CRMApi.Entity
{
    public class Role
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string Metadata { get; set; } 
    }

}
