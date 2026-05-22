using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UpdateWellDto
    {
        [StringLength(100, ErrorMessage = "Наименование не длиннее 100 символов.")]
        public string? Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Дебит должен быть положительным.")]
        public double? FlowRate { get; set; }

        [StringLength(50, ErrorMessage = "Тип скважины не длиннее 50 символов.")]
        [RegularExpression("газовая|нефтяная|водяная", ErrorMessage = "Тип: газовая, нефтяная, водяная")]
        public string? WellType { get; set; }

        [RegularExpression("в работе|консервация|ликвидирована", ErrorMessage = "Состояние: в работе, консервация, ликвидирована")]
        public string? Status { get; set; }

        [Range(0, 100, ErrorMessage = "Обводнённость от 0 до 100.")]
        public double? WaterCut { get; set; }

        
        public int? WellPadId { get; set; }
    }
}