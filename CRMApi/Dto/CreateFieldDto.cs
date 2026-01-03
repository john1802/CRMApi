namespace CRMApi.Dto
{
    public class CreateFieldDto
    {
        public string Name { get; set; }     // "email"
        public string Label { get; set; }    // "Email"
        public string DataType { get; set; } // "text","number","date","dropdown",...
        public bool IsRequired { get; set; }
        public int SortOrder { get; set; } = 0;
        public int RowNum { get; set; } = 0;
        public int ColNum { get; set; } = 0;
        public int ColSpan { get; set; } = 12;
        public string? OptionsJson { get; set; }    // JSON array for dropdown
        public string? ValidationJson { get; set; } // JSON constraints
        public string? UiMetaJson { get; set; }     // JSON UI hints
        public Guid? LookupEntityId { get; set; }
    }
}
