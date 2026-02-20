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
    public class UplatasController : ControllerBase
    {
        private readonly DataContext _context;

        public UplatasController(DataContext context)
        {
            _context = context;
        }
        // GET: api/Uplate
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Uplata>>> GetUplate()
        {
            return await _context.Uplate
                .Include(up => up.Ugovor!)                // Poveži uplatu sa ugovorom
                    .ThenInclude(ug => ug.Stanar!)        // Iz ugovora odmah povuci i stanara
                .Include(up => up.Ugovor!)
                    .ThenInclude(ug => ug.Stan!)          // Iz ugovora odmah povuci i stan
                .ToListAsync();
        }

        // GET: api/Uplate/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Uplata>> GetUplata(int id)
        {
            var uplata = await _context.Uplate
                .Include(up => up.Ugovor!)
                    .ThenInclude(ug => ug.Stanar!)
                .Include(up => up.Ugovor!)
                    .ThenInclude(ug => ug.Stan!)
                .FirstOrDefaultAsync(m => m.IdUplate == id);

            if (uplata == null)
            {
                return NotFound();
            }

            return uplata;
        }

        // PUT: api/Uplatas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUplata(int id, Uplata uplata)
        {
            if (id != uplata.IdUplate)
            {
                return BadRequest();
            }

            _context.Entry(uplata).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UplataExists(id))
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

        // POST: api/Uplatas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Uplata>> PostUplata(Uplata uplata)
        {
            _context.Uplate.Add(uplata);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUplata", new { id = uplata.IdUplate }, uplata);
        }

        // DELETE: api/Uplatas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUplata(int id)
        {
            var uplata = await _context.Uplate.FindAsync(id);
            if (uplata == null)
            {
                return NotFound();
            }

            _context.Uplate.Remove(uplata);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UplataExists(int id)
        {
            return _context.Uplate.Any(e => e.IdUplate == id);
        }
    }
}
