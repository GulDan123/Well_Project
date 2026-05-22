using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    [Table("WellPads")]
    [Comment("Кустовые площадки (Кусты)")]
    public class WellPad
    {
        [Key]
        [Comment("Уникальный идентификатор кустовой площадки")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("Номер или имя куста (например: Куст 104)")]
        public string Name { get; set; } = string.Empty;

     
        [Comment("Ссылка на месторождение, где расположен куст")]
        public int FieldId { get; set; }

        public Field? Field { get; set; }

    
        [Comment("Ссылка на ЦДНГ, который обслуживает этот куст")]
        public int CdngId { get; set; }

        public Cdng? Cdng { get; set; }

      
        public List<Well> Wells { get; set; } = new();
    }
}