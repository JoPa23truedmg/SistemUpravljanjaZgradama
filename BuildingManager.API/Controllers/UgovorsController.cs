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
    public class UgovorsController : ControllerBase
    {
        private readonly DataContext _context;

        public UgovorsController(DataContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ugovor>>> GetUgovori()
        {
            return await _context.Ugovori
                .Include(u => u.Stan)   
                .Include(u => u.Stanar) 
                .ToListAsync();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Ugovor>> GetUgovor(int id)
        {
            var ugovor = await _context.Ugovori
                .Include(u => u.Stan)
                .Include(u => u.Stanar)
                .FirstOrDefaultAsync(m => m.IdUgovora == id);

            if (ugovor == null)
            {
                return NotFound();
            }

            return ugovor;
        }

        
        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUgovor(int id, Ugovor ugovor)
        {
            if (id != ugovor.IdUgovora)
            {
                return BadRequest();
            }

            _context.Entry(ugovor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UgovorExists(id))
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
        public async Task<ActionResult<Ugovor>> PostUgovor(Ugovor ugovor)
        {
            _context.Ugovori.Add(ugovor);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUgovor", new { id = ugovor.IdUgovora }, ugovor);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUgovor(int id)
        {
            var ugovor = await _context.Ugovori.FindAsync(id);
            if (ugovor == null)
            {
                return NotFound();
            }

            _context.Ugovori.Remove(ugovor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UgovorExists(int id)
        {
            return _context.Ugovori.Any(e => e.IdUgovora == id);
        }
    }
}
