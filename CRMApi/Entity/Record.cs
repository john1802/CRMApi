namespace CRMApi.Entity
{
    public class Record
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid EntityId { get; set; }
        public string Data { get; set; } 
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
