namespace CRMApi.Entity
{
    public class EntityMeta
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Config { get; set; }   
        public DateTime CreatedAt { get; set; }
    }

}
