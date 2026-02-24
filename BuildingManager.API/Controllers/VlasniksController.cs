using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BuildingManager.API.Data;
using BuildingManager.Shared.Models;
using Microsoft.AspNetCore.Authorization;

namespace BuildingManager.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class VlasniksController : ControllerBase
    {
        private readonly DataContext _context;

        public VlasniksController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vlasnik>>> GetVlasnici()
        {
            return await _context.Vlasnici.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Vlasnik>> GetVlasnik(int id)
        {
            var vlasnik = await _context.Vlasnici.FindAsync(id);
            if (vlasnik == null) return NotFound();
            return vlasnik;
        }

        [HttpPost]
        public async Task<ActionResult<Vlasnik>> PostVlasnik(Vlasnik vlasnik)
        {
            _context.Vlasnici.Add(vlasnik);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVlasnik), new { id = vlasnik.IdVlasnika }, vlasnik);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVlasnik(int id)
        {
            var vlasnik = await _context.Vlasnici.FindAsync(id);
            if (vlasnik == null) return NotFound();
            _context.Vlasnici.Remove(vlasnik);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}