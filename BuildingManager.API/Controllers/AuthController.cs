using BuildingManager.API.Data;
using BuildingManager.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BuildingManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly DataContext _context;

        public AuthController(IConfiguration config, DataContext context)
        {
            _config = config;
            _context = context;
        }

        
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            if (login == null)
            {
                return BadRequest("Podaci za prijavu su neispravni.");
            }

            // Provera korisnika u bazi podataka
            
            var user = await _context.Korisnici
                .FirstOrDefaultAsync(u => u.Email == login.Email && u.Lozinka == login.Lozinka);

            if (user == null)
            {
                return Unauthorized("Pogrešan email ili lozinka!");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.IdKorisnika.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Uloga ?? "Korisnik")
            };

            var keyString = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(keyString))
            {
                return StatusCode(500, "JWT Key nije konfigurisan na serveru.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                userEmail = user.Email,
                userRole = user.Uloga ?? "Korisnik"
            });
        }

       
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            if (model == null)
            {
                return BadRequest("Podaci za registraciju nisu stigli.");
            }

            
            var userExists = await _context.Korisnici.AnyAsync(u => u.Email == model.Email);
            if (userExists)
            {
                return BadRequest("Korisnik sa ovom email adresom već postoji.");
            }

            
            var noviKorisnik = new Korisnik
            {
                Email = model.Email,
                Lozinka = model.Password, 
                Uloga = "Korisnik" 
            };

            try
            {
                _context.Korisnici.Add(noviKorisnik);
                await _context.SaveChangesAsync();
                return Ok("Registracija uspešna!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greška pri upisu u bazu: {ex.Message}");
            }
        }
    }
}