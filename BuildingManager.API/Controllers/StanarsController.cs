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

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stanar>>> GetStanari()
        {
            return await _context.Stanari.ToListAsync();
        }

        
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
        
        [HttpPost]
        public async Task<ActionResult<Stanar>> PostStanar(Stanar stanar)
        {
            _context.Stanari.Add(stanar);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStanar", new { id = stanar.IdStanara }, stanar);
        }

        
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
