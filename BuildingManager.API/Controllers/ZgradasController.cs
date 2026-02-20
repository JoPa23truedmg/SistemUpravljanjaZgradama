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
    public class ZgradasController : ControllerBase
    {
        private readonly DataContext _context;

        public ZgradasController(DataContext context)
        {
            _context = context;
        }

        // GET: api/Zgradas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zgrada>>> GetZgrade()
        {
            return await _context.Zgrade.ToListAsync();
        }

        // GET: api/Zgradas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Zgrada>> GetZgrada(int id)
        {
            var zgrada = await _context.Zgrade.FindAsync(id);

            if (zgrada == null)
            {
                return NotFound();
            }

            return zgrada;
        }

        // PUT: api/Zgradas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutZgrada(int id, Zgrada zgrada)
        {
            if (id != zgrada.IdZgrade)
            {
                return BadRequest();
            }

            _context.Entry(zgrada).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ZgradaExists(id))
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

        // POST: api/Zgradas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Zgrada>> PostZgrada(Zgrada zgrada)
        {
            _context.Zgrade.Add(zgrada);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetZgrada", new { id = zgrada.IdZgrade }, zgrada);
        }

        // DELETE: api/Zgradas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZgrada(int id)
        {
            var zgrada = await _context.Zgrade.FindAsync(id);
            if (zgrada == null)
            {
                return NotFound();
            }

            _context.Zgrade.Remove(zgrada);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ZgradaExists(int id)
        {
            return _context.Zgrade.Any(e => e.IdZgrade == id);
        }
    }
}
