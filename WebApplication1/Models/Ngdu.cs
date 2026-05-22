using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("Ngdu")]
    public class Ngdu
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

      
        public int SubsidiaryId { get; set; }
        public Subsidiary? Subsidiary { get; set; } 

        
        public List<Cdng> Cdngs { get; set; } = new();
    }
}