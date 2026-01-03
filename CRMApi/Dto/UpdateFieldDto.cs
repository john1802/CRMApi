namespace CRMApi.Dto
{
    public class UpdateFieldDto
    {
        public string Label { get; set; }
        public bool IsRequired { get; set; }
        public int SortOrder { get; set; }
        public int RowNum { get; set; }
        public int ColNum { get; set; }
        public int ColSpan { get; set; }
        public string? OptionsJson { get; set; }
        public string? ValidationJson { get; set; }
        public string? UiMetaJson { get; set; }
    }
}
