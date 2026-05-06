using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RockMusicAPI.Data;
using RockMusicAPI.Models;

namespace RockMusicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BandsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BandsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? genre,
            [FromQuery] string? country,
            [FromQuery] bool? active)
        {
            var query = _db.Bands.AsQueryable();
            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(b => b.Genre.ToLower().Contains(genre.ToLower()));
            if (!string.IsNullOrWhiteSpace(country))
                query = query.Where(b => b.Country.ToLower().Contains(country.ToLower()));
            if (active.HasValue)
                query = query.Where(b => b.IsActive == active.Value);
            return Ok(await query.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var band = await _db.Bands.FindAsync(id);
            return band is null ? NotFound() : Ok(band);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Band band)
        {
            _db.Bands.Add(band);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = band.Id }, band);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Band band)
        {
            if (id != band.Id) return BadRequest();
            _db.Entry(band).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var band = await _db.Bands.FindAsync(id);
            if (band is null) return NotFound();
            _db.Bands.Remove(band);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}