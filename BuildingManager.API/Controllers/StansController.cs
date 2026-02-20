using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BuildingManager.API.Data;
using BuildingManager.Shared.Models;

namespace BuildingManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StansController : ControllerBase
    {
        private readonly DataContext _context;

        public StansController(DataContext context)
        {
            _context = context;
        }

        // GET: api/Stans
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stan>>> GetStanovi()
        {
            return await _context.Stanovi.ToListAsync();
        }

        // GET: api/Stans/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Stan>> GetStan(int id)
        {
            // Umesto FindAsync, koristimo FirstOrDefaultAsync sa Include-om
            var stan = await _context.Stanovi
                .Include(s => s.Zgrada) // Ovo "lepi" podatke o zgradi uz stan
                .FirstOrDefaultAsync(m => m.IdStana == id);

            if (stan == null)
            {
                return NotFound();
            }

            return stan;
        }
        // PUT: api/Stans/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStan(int id, Stan stan)
        {
            if (id != stan.IdStana)
            {
                return BadRequest();
            }

            _context.Entry(stan).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StanExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Stans
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Stan>> PostStan(Stan stan)
        {
            _context.Stanovi.Add(stan);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStan", new { id = stan.IdStana }, stan);

        }

        // DELETE: api/Stans/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStan(int id)
        {
            var stan = await _context.Stanovi.FindAsync(id);
            if (stan == null)
            {
                return NotFound();
            }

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
