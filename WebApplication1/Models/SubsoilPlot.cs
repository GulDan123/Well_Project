using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models
{
    [Table("SubsoilPlots")]
    [Comment("Лицензионные участки недр")]
    public class SubsoilPlot
    {
        [Key]
        [Comment("Уникальный идентификатор участка недр")]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        [Comment("Наименование лицензионного участка недр")]
        public string Name { get; set; } = string.Empty;

       
        public List<Field> Fields { get; set; } = new();
    }
}