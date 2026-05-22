using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("Wells")]
    public class Well
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование скважины обязательно.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public double FlowRate { get; set; }

        [Required]
        [StringLength(50)]
        public string WellType { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        [Range(0, 100)]
        public double? WaterCut { get; set; }

      
        public int WellPadId { get; set; }
        public WellPad? WellPad { get; set; }
    }
}