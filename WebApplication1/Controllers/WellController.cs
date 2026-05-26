using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    public class WellDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double FlowRate { get; set; }
        public string WellType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double? WaterCut { get; set; }
        public string NgduName { get; set; } = "-";
        public string CdngName { get; set; } = "-";
        public string WellPadName { get; set; } = "-";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class WellController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WellController(ApplicationDbContext context)
        {
            _context = context;
        }

        public class PagedResult<T>
        {
            public List<T> Items { get; set; } = new();
            public int TotalCount { get; set; }
        }

        // Четко указываем маршрут "all", чтобы Swagger не конфликтовал с Radzen
        [HttpGet("all")]
        public async Task<IActionResult> GetAllWells(
            [FromQuery] int page = 0,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? search = null,
            [FromQuery] int? ngduId = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool descending = false)
        {
            var query = _context.Wells
                .Include(w => w.WellPad).ThenInclude(wp => wp.Cdng).ThenInclude(c => c.Ngdu)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(w => w.Name.Contains(search) || w.WellType.Contains(search));
            }

            if (ngduId.HasValue)
            {
                query = query.Where(w => w.WellPad.Cdng.NgduId == ngduId.Value);
            }

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "name":
                        query = descending ? query.OrderByDescending(w => w.Name) : query.OrderBy(w => w.Name);
                        break;
                    case "flowrate":
                        query = descending ? query.OrderByDescending(w => w.FlowRate) : query.OrderBy(w => w.FlowRate);
                        break;
                    case "welltype":
                        query = descending ? query.OrderByDescending(w => w.WellType) : query.OrderBy(w => w.WellType);
                        break;
                    case "status":
                        query = descending ? query.OrderByDescending(w => w.Status) : query.OrderBy(w => w.Status);
                        break;
                    case "watercut":
                        query = descending ? query.OrderByDescending(w => w.WaterCut) : query.OrderBy(w => w.WaterCut);
                        break;
                    case "wellpad":
                        query = descending ? query.OrderByDescending(w => w.WellPad.Name) : query.OrderBy(w => w.WellPad.Name);
                        break;
                    case "cdng":
                        query = descending ? query.OrderByDescending(w => w.WellPad.Cdng.Name) : query.OrderBy(w => w.WellPad.Cdng.Name);
                        break;
                    case "ngdu":
                        query = descending ? query.OrderByDescending(w => w.WellPad.Cdng.Ngdu.Name) : query.OrderBy(w => w.WellPad.Cdng.Ngdu.Name);
                        break;
                    default:
                        query = query.OrderBy(w => w.Id);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(w => w.Id);
            }

            var totalCount = await query.CountAsync();

            var items = await query.Skip(page * pageSize).Take(pageSize)
                .Select(w => new WellDto
                {
                    Id = w.Id,
                    Name = w.Name,
                    FlowRate = w.FlowRate,
                    WellType = w.WellType,
                    Status = w.Status,
                    WaterCut = w.WaterCut,
                    WellPadName = w.WellPad != null ? w.WellPad.Name : "-",
                    CdngName = (w.WellPad != null && w.WellPad.Cdng != null) ? w.WellPad.Cdng.Name : "-",
                    NgduName = (w.WellPad != null && w.WellPad.Cdng != null && w.WellPad.Cdng.Ngdu != null) ? w.WellPad.Cdng.Ngdu.Name : "-"
                })
                .ToListAsync();

            return Ok(new PagedResult<WellDto> { Items = items, TotalCount = totalCount });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWellById(int id)
        {
            var well = await _context.Wells
                .Include(w => w.WellPad).ThenInclude(wp => wp.Cdng).ThenInclude(c => c.Ngdu)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (well == null) return NotFound();
            return Ok(well);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWell([FromBody] Well well)
        {
            _context.Wells.Add(well);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetWellById), new { id = well.Id }, well);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateWell(int id, [FromBody] UpdateWellDto dto)
        {
            var well = await _context.Wells.FindAsync(id);
            if (well == null) return NotFound();

            if (dto.Name != null) well.Name = dto.Name;
            if (dto.FlowRate != null) well.FlowRate = dto.FlowRate.Value;
            if (dto.WellType != null) well.WellType = dto.WellType;
            if (dto.Status != null) well.Status = dto.Status;
            if (dto.WaterCut != null) well.WaterCut = dto.WaterCut;

            await _context.SaveChangesAsync();
            return Ok(well);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWell(int id)
        {
            var well = await _context.Wells.FindAsync(id);
            if (well == null) return NotFound();

            _context.Wells.Remove(well);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // Наш главный метод для Radzen таблиц
        [HttpGet("radzen")]
        public async Task<IActionResult> GetRadzenWells(
            [FromQuery] int skip = 0,
            [FromQuery] int top = 50,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool descending = false,
            [FromQuery] int? ngduId = null,
            [FromQuery] string? wellSearch = null,
            [FromQuery] string? ngduSearch = null,
            [FromQuery] string? cdngSearch = null,
            [FromQuery] string? wellPadSearch = null,
            [FromQuery] string? wellTypeSearch = null,
            [FromQuery] string? statusSearch = null,
            [FromQuery] string? flowRateSearch = null,
            [FromQuery] string? waterCutSearch = null)
        {
            var query = _context.Wells
                .Include(w => w.WellPad).ThenInclude(wp => wp.Cdng).ThenInclude(c => c.Ngdu)
                .AsQueryable();

            // 1. Фильтры строк
            if (ngduId.HasValue) query = query.Where(w => w.WellPad.Cdng.NgduId == ngduId.Value);
            if (!string.IsNullOrWhiteSpace(wellSearch)) query = query.Where(w => w.Name.Contains(wellSearch));
            if (!string.IsNullOrWhiteSpace(ngduSearch)) query = query.Where(w => w.WellPad.Cdng.Ngdu.Name.Contains(ngduSearch));
            if (!string.IsNullOrWhiteSpace(cdngSearch)) query = query.Where(w => w.WellPad.Cdng.Name.Contains(cdngSearch));
            if (!string.IsNullOrWhiteSpace(wellPadSearch)) query = query.Where(w => w.WellPad.Name.Contains(wellPadSearch));
            if (!string.IsNullOrWhiteSpace(wellTypeSearch)) query = query.Where(w => w.WellType.Contains(wellTypeSearch));
            if (!string.IsNullOrWhiteSpace(statusSearch)) query = query.Where(w => w.Status.Contains(statusSearch));

            // 2. Фильтры чисел (Парсинг инвариантной культуры: понимает и точку, и запятую)
            if (!string.IsNullOrWhiteSpace(flowRateSearch))
            {
                var normalized = flowRateSearch.Trim().Replace(',', '.');
                if (double.TryParse(normalized, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double flowVal))
                {
                    query = query.Where(w => Math.Abs(w.FlowRate - flowVal) < 0.01);
                }
            }

            if (!string.IsNullOrWhiteSpace(waterCutSearch))
            {
                var normalized = waterCutSearch.Trim().Replace(',', '.');
                if (double.TryParse(normalized, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double waterVal))
                {
                    query = query.Where(w => w.WaterCut.HasValue && Math.Abs(w.WaterCut.Value - waterVal) < 0.01);
                }
            }

            var totalCount = await query.CountAsync();

            // 3. Сортировка по всем доступным столбцам
            if (!string.IsNullOrEmpty(sortBy))
            {
                var sortColumn = sortBy.Split(' ')[0].ToLower();
                query = sortColumn switch
                {
                    "name" => descending ? query.OrderByDescending(w => w.Name) : query.OrderBy(w => w.Name),
                    "flowrate" => descending ? query.OrderByDescending(w => w.FlowRate) : query.OrderBy(w => w.FlowRate),
                    "welltype" => descending ? query.OrderByDescending(w => w.WellType) : query.OrderBy(w => w.WellType),
                    "status" => descending ? query.OrderByDescending(w => w.Status) : query.OrderBy(w => w.Status),
                    "watercut" => descending ? query.OrderByDescending(w => w.WaterCut) : query.OrderBy(w => w.WaterCut),
                    "ngduname" => descending ? query.OrderByDescending(w => w.WellPad.Cdng.Ngdu.Name) : query.OrderBy(w => w.WellPad.Cdng.Ngdu.Name),
                    "cdngname" => descending ? query.OrderByDescending(w => w.WellPad.Cdng.Name) : query.OrderBy(w => w.WellPad.Cdng.Name),
                    "wellpadname" => descending ? query.OrderByDescending(w => w.WellPad.Name) : query.OrderBy(w => w.WellPad.Name),
                    _ => query.OrderBy(w => w.Id)
                };
            }
            else
            {
                query = query.OrderBy(w => w.Id);
            }

            // 4. Пагинация и проекция данных
            var items = await query.Skip(skip).Take(top).Select(w => new WellDto
            {
                Id = w.Id,
                Name = w.Name,
                FlowRate = w.FlowRate,
                WellType = w.WellType,
                Status = w.Status,
                WaterCut = w.WaterCut,
                NgduName = w.WellPad.Cdng.Ngdu.Name ?? "-",
                CdngName = w.WellPad.Cdng.Name ?? "-",
                WellPadName = w.WellPad.Name ?? "-"
            }).ToListAsync();

            return Ok(new { Items = items, TotalCount = totalCount });
        }
    }
}