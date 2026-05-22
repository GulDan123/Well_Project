using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("Subsidiaries")] 
    public class Subsidiary
    {
        [Key] 
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        
        public List<Ngdu> Ngdus { get; set; } = new();
    }
}