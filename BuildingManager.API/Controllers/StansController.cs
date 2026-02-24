using BuildingManager.API.Data;
using BuildingManager.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuildingManager.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StansController : ControllerBase
    {
        private readonly DataContext _context;

        public StansController(DataContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stan>>> GetStanovi()
        {
            
            return await _context.Stanovi
                .Include(s => s.Vlasnik)
                .AsNoTracking() 
                .ToListAsync();
        }

        
        [HttpGet("Slobodni")]
        public async Task<ActionResult<IEnumerable<Stan>>> GetSlobodniStanovi()
        {
            return await _context.Stanovi
                .Where(s => s.Status == "Slobodan")
                .Include(s => s.Zgrada)
                .ToListAsync();
        }

        
        [HttpGet("Zgrada/{zgradaId}")]
        public async Task<ActionResult<IEnumerable<Stan>>> GetStanoviPoZgradi(int zgradaId)
        {
            return await _context.Stanovi
                .Where(s => s.IdZgrade == zgradaId)
                .Include(s => s.Vlasnik)
                .ToListAsync();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Stan>> GetStan(int id)
        {
            var stan = await _context.Stanovi
                .Include(s => s.Zgrada)
                .Include(s => s.Vlasnik)
                .FirstOrDefaultAsync(m => m.IdStana == id);

            if (stan == null) return NotFound();

            return stan;
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStan(int id, Stan stan)
        {
            if (id != stan.IdStana) return BadRequest();

            // Automatski ažuriramo status ako se dodeli vlasnik
            if (stan.IdVlasnika != null && stan.Status == "Slobodan")
            {
                stan.Status = "Zauzet";
            }

            _context.Entry(stan).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StanExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        
        [HttpPost]
        public async Task<ActionResult<Stan>> PostStan(Stan stan)
        {
            _context.Stanovi.Add(stan);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStan", new { id = stan.IdStana }, stan);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStan(int id)
        {
            var stan = await _context.Stanovi.FindAsync(id);
            if (stan == null) return NotFound();

            _context.Stanovi.Remove(stan);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StanExists(int id)
        {
            return _context.Stanovi.Any(e => e.IdStana == id);
        }
    }
}