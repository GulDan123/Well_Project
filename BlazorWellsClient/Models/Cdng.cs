namespace BlazorWellsClient.Models
{
    public class Cdng
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int NgduId { get; set; }
        public Ngdu? Ngdu { get; set; }
    }
}