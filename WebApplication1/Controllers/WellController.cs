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



        [HttpGet]
        public async Task<IActionResult> GetAllWells([FromQuery] int page = 0, [FromQuery] int pageSize = 50, [FromQuery] string? search = null, [FromQuery] int? ngduId = null)
        {
            
            var query = _context.Wells
                .Include(w => w.WellPad)
                    .ThenInclude(wp => wp.Field)
                .Include(w => w.WellPad)
                    .ThenInclude(wp => wp.Cdng)
                        .ThenInclude(c => c.Ngdu)
                            .ThenInclude(n => n.Subsidiary)
                .AsNoTracking();

            if (ngduId.HasValue)
            {
                query = query.Where(x => x.WellPad != null &&
                                         x.WellPad.Cdng != null &&
                                         x.WellPad.Cdng.NgduId == ngduId.Value);
            }

           
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Name.Contains(search) ||
                                         (x.WellPad != null && x.WellPad.Name.Contains(search)) ||
                                         (x.WellType != null && x.WellType.Contains(search)));
            }

          
            int totalCount = await query.CountAsync();

            
            var items = await query
                .Skip(page * pageSize)
                .Take(pageSize)
                .ToListAsync();

            
            return Ok(new PagedResult<Well> { Items = items, TotalCount = totalCount });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWellById(int id)
        {
            var well = await _context.Wells
                .Include(w => w.WellPad)
                    .ThenInclude(wp => wp.Field)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (well == null)
                return NotFound($"Скважина с ID {id} не найдена.");

            return Ok(well);
        }

        [HttpGet("byname")]
        public async Task<IActionResult> GetWellsByName([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest("Не указано наименование скважины.");

            var wells = await _context.Wells
                .Where(w => w.Name.Contains(name))
                .Include(w => w.WellPad)
                .ToListAsync();

            if (!wells.Any())
                return NotFound($"Скважины с наименованием, содержащим '{name}', не найдены.");

            return Ok(wells);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWell([FromBody] Well well)
        {
            if (well == null)
                return BadRequest("Данные скважины не указаны.");

            if (string.IsNullOrWhiteSpace(well.Name))
                return BadRequest("Наименование скважины обязательно.");

            if (string.IsNullOrWhiteSpace(well.WellType))
                return BadRequest("Тип скважины обязателен.");

            if (string.IsNullOrWhiteSpace(well.Status))
                return BadRequest("Состояние обязательно.");

            var allowedTypes = new[] { "газовая", "нефтяная", "водяная", "нагнетательная", "водозаборная" };
            if (!allowedTypes.Contains(well.WellType, StringComparer.OrdinalIgnoreCase))
                return BadRequest("Недопустимый тип скважины.");

            var allowedStatuses = new[] { "в работе", "консервация", "ликвидирована", "ожидание КРС", "освоение" };
            if (!allowedStatuses.Contains(well.Status, StringComparer.OrdinalIgnoreCase))
                return BadRequest("Недопустимое состояние скважины.");

            var conflict = await _context.Wells.AnyAsync(w =>
                w.WellPadId == well.WellPadId && w.Name == well.Name);

            if (conflict)
                return Conflict($"Скважина с именем '{well.Name}' уже существует на этой кустовой площадке.");

            _context.Wells.Add(well);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWellById), new { id = well.Id }, well);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateWell(int id, [FromBody] UpdateWellDto dto)
        {
            if (dto == null)
                return BadRequest("Данные для обновления не указаны.");

            var well = await _context.Wells.FindAsync(id);
            if (well == null)
                return NotFound($"Скважина с ID {id} не найдена.");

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
            if (well == null)
                return NotFound($"Скважина с ID {id} не найдена.");

            _context.Wells.Remove(well);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}