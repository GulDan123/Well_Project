using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    [Table("Fields")]
    [Comment("Справочник месторождений")]
    public class Field
    {
        [Key]
        [Comment("Уникальный идентификатор месторождения")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("Наименование месторождения")]
        public string Name { get; set; } = string.Empty;

        
        [Comment("Ссылка на лицензионный участок")]
        public int SubsoilPlotId { get; set; }

        public SubsoilPlot? SubsoilPlot { get; set; } 

        
        public List<WellPad> WellPads { get; set; } = new();
    }
}