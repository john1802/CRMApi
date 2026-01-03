namespace CRMApi.Dto
{
    public class CreateEntityDto
    {
        public string Name { get; set; }       
        public string Slug { get; set; }        // e.g. "leads" (unique per tenant)
        public string? ConfigJson { get; set; } // optional JSON
    }
}
