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
    public class StanarsController : ControllerBase
    {
        private readonly DataContext _context;

        public StanarsController(DataContext context)
        {
            _context = context;
        }

        // GET: api/Stanars
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stanar>>> GetStanari()
        {
            return await _context.Stanari.ToListAsync();
        }

        // GET: api/Stanars/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Stanar>> GetStanar(int id)
        {
            var stanar = await _context.Stanari.FindAsync(id);

            if (stanar == null)
            {
                return NotFound();
            }

            return stanar;
        }

        // PUT: api/Stanars/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStanar(int id, Stanar stanar)
        {
            if (id != stanar.IdStanara)
            {
                return BadRequest();
            }

            _context.Entry(stanar).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StanarExists(id))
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

        // POST: api/Stanars
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Stanar>> PostStanar(Stanar stanar)
        {
            _context.Stanari.Add(stanar);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStanar", new { id = stanar.IdStanara }, stanar);
        }

        // DELETE: api/Stanars/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStanar(int id)
        {
            var stanar = await _context.Stanari.FindAsync(id);
            if (stanar == null)
            {
                return NotFound();
            }

            _context.Stanari.Remove(stanar);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StanarExists(int id)
        {
            return _context.Stanari.Any(e => e.IdStanara == id);
        }
    }
}
