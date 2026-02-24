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
    public class ZgradasController : ControllerBase
    {
        private readonly DataContext _context;

        public ZgradasController(DataContext context)
        {
            _context = context;
        }

        

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zgrada>>> GetZgrade()
        {
            return await _context.Zgrade.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Zgrada>> GetZgrada(int id)
        {
            var zgrada = await _context.Zgrade.FindAsync(id);
            if (zgrada == null) return NotFound();
            return zgrada;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutZgrada(int id, Zgrada zgrada)
        {
            if (id != zgrada.IdZgrade) return BadRequest();
            _context.Entry(zgrada).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZgradaExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Zgrada>> PostZgrada(Zgrada zgrada)
        {
            _context.Zgrade.Add(zgrada);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetZgrada", new { id = zgrada.IdZgrade }, zgrada);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZgrada(int id)
        {
            var zgrada = await _context.Zgrade.FindAsync(id);
            if (zgrada == null) return NotFound();
            _context.Zgrade.Remove(zgrada);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        

        [HttpGet("stats")]
        public async Task<ActionResult<DashboardStats>> GetStats()
        {
            
            var stats = new DashboardStats
            {
                UkupnoZgrada = await _context.Zgrade.CountAsync(),
                UkupnoStanova = await _context.Stanovi.CountAsync(),
                SlobodnihStanova = await _context.Stanovi.CountAsync(s => s.Status == "Slobodan"),
                ZauzetihStanova = await _context.Stanovi.CountAsync(s => s.Status == "Zauzet")
            };

            return Ok(stats);
        }

        private bool ZgradaExists(int id)
        {
            return _context.Zgrade.Any(e => e.IdZgrade == id);
        }
    }
}