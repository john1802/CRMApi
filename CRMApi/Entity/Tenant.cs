namespace CRMApi.Entity
{
    public class Tenant
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string SubDomain { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
