namespace CRMApi.Entity
{
    public class Workflow
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid? EntityId { get; set; }
        public string Name { get; set; }
        public string Trigger { get; set; }
        public string WorkflowJson { get; set; }
        public bool Enabled { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
