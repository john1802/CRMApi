namespace CRMApi.Entity
{
    public class FieldMeta
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid EntityId { get; set; }

        public string Name { get; set; }
        public string Label { get; set; }
        public string DataType { get; set; }
        public bool IsRequired { get; set; }

        public int SortOrder { get; set; }
        public int RowNum { get; set; }
        public int ColNum { get; set; }
        public int ColSpan { get; set; }

        public string Options { get; set; }       
        public string Validation { get; set; }    
        public string UiMeta { get; set; }

        public Guid? LookupEntityId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
