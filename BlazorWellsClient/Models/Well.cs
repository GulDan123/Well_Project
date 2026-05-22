using System.ComponentModel.DataAnnotations;

namespace BlazorWellsClient.Models
{
    public class Well
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название скважины обязательно")]
        public string Name { get; set; } = string.Empty;

        public double FlowRate { get; set; }

        [Required(ErrorMessage = "Укажите тип скважины")]
        public string WellType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите состояние скважины")]
        public string Status { get; set; } = string.Empty;

        public double? WaterCut { get; set; }

        
        public int WellPadId { get; set; }
        public WellPad? WellPad { get; set; }
    }
}