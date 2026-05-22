namespace BlazorWellsClient.Models
{
    public class WellPad
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int FieldId { get; set; }
        public Field? Field { get; set; }
        public int CdngId { get; set; }
        public Cdng? Cdng { get; set; }
    }
}