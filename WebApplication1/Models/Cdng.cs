using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    [Table("Cdng")] 
    [Comment("Цеха добычи нефти и газа (ЦДНГ)")] 
    public class Cdng
    {
        [Key] 
        [Comment("Уникальный идентификатор цеха")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("Номер или название цеха (например: ЦДНГ-1)")]
        public string Name { get; set; } = string.Empty;

        
        [Comment("Ссылка на НГДУ, в которое входит цех")]
        public int NgduId { get; set; }

        public Ngdu? Ngdu { get; set; } 

        
        public List<WellPad> WellPads { get; set; } = new();
    }
}