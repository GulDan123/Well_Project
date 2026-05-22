namespace BlazorWellsClient.Models
{
    public class Ngdu
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SubsidiaryId { get; set; }
        public Subsidiary? Subsidiary { get; set; }
    }
}