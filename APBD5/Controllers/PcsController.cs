using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCManager.Data;
using PCManager.DTOs;
using PCManager.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PCManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PcsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PcsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PCResponseDto>>> GetPCs()
        {
            var pcs = await _context.PCs
                .Select(p => new PCResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Weight = p.Weight,
                    Warranty = p.Warranty,
                    CreatedAt = p.CreatedAt,
                    Stock = p.Stock
                })
                .ToListAsync();

            return Ok(pcs);
        }

        [HttpGet("{id}/components")]
        public async Task<ActionResult<PCDetailsResponseDto>> GetPCWithComponents(int id)
        {
            var pc = await _context.PCs
                .Include(p => p.PCComponents)
                    .ThenInclude(pcComp => pcComp.Component)
                        .ThenInclude(c => c.Manufacturer)
                .Include(p => p.PCComponents)
                    .ThenInclude(pcComp => pcComp.Component)
                        .ThenInclude(c => c.Type)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pc == null)
            {
                return NotFound();
            }

            var response = new PCDetailsResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PCComponents.Select(pcComp => new PCComponentDto
                {
                    Amount = pcComp.Amount,
                    Component = new ComponentDto
                    {
                        Code = pcComp.Component.Code,
                        Name = pcComp.Component.Name,
                        Description = pcComp.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcComp.Component.Manufacturer.Id,
                            Abbreviation = pcComp.Component.Manufacturer.Abbreviation,
                            FullName = pcComp.Component.Manufacturer.FullName,
                            FoundationDate = pcComp.Component.Manufacturer.FoundationDate.ToString("yyyy-MM-dd")
                        },
                        Type = new TypeDto
                        {
                            Id = pcComp.Component.Type.Id,
                            Abbreviation = pcComp.Component.Type.Abbreviation,
                            Name = pcComp.Component.Type.Name
                        }
                    }
                }).ToList()
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<PCResponseDto>> CreatePC([FromBody] PCCreateUpdateDto request)
        {
            if (request == null) return BadRequest();

            var newPc = new PC
            {
                Name = request.Name,
                Weight = request.Weight,
                Warranty = request.Warranty,
                CreatedAt = request.CreatedAt,
                Stock = request.Stock
            };

            _context.PCs.Add(newPc);
            await _context.SaveChangesAsync();

            var responseDto = new PCResponseDto
            {
                Id = newPc.Id,
                Name = newPc.Name,
                Weight = newPc.Weight,
                Warranty = newPc.Warranty,
                CreatedAt = newPc.CreatedAt,
                Stock = newPc.Stock
            };

            return CreatedAtAction(nameof(GetPCWithComponents), new { id = newPc.Id }, responseDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePC(int id, [FromBody] PCCreateUpdateDto request)
        {
            if (request == null) return BadRequest();

            var pc = await _context.PCs.FindAsync(id);
            if (pc == null)
            {
                return NotFound();
            }

            pc.Name = request.Name;
            pc.Weight = request.Weight;
            pc.Warranty = request.Warranty;
            pc.CreatedAt = request.CreatedAt;
            pc.Stock = request.Stock;

            await _context.SaveChangesAsync();

            return Ok(new PCResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePC(int id)
        {
            var pc = await _context.PCs
                .Include(p => p.PCComponents)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pc == null)
            {
                return NotFound();
            }

            _context.PCComponents.RemoveRange(pc.PCComponents);
            _context.PCs.Remove(pc);
            
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}