
using EquipmentRental.Application.DTOs;
using EquipmentRental.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Api.Controllers;

[ApiController]
[Route("api/equipment")]
public class EquipmentController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EquipmentController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EquipmentDto>>> GetAll(
        [FromQuery] bool onlyAvailable = false)
    {
        var query = _context.Equipment.AsNoTracking();

        if (onlyAvailable)
        {
            query = query.Where(e => e.IsAvailable);
        }

        var equipment = await query
            .OrderBy(e => e.Id)
            .Select(e => new EquipmentDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                PricePerDay = e.PricePerDay,
                ImageUrl = e.ImageUrl,
                IsAvailable = e.IsAvailable
            })
            .ToListAsync();

        return Ok(equipment);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EquipmentDto>> GetById(int id)
    {
        var equipment = await _context.Equipment
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EquipmentDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                PricePerDay = e.PricePerDay,
                ImageUrl = e.ImageUrl,
                IsAvailable = e.IsAvailable
            })
            .FirstOrDefaultAsync();

        if (equipment == null)
        {
            return NotFound();
        }

        return Ok(equipment);
    }
}
