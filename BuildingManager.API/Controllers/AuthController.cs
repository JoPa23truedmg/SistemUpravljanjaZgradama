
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

        // POST: api/Auth/login
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            if (login == null)
            {
                return BadRequest("Podaci za prijavu su neispravni.");
            }

            // 1. Provera korisnika u bazi podataka
            // Koristimo FirstOrDefaultAsync da ne blokiramo nit (thread)
            var user = _context.Korisnici
     .ToList()
     .FirstOrDefault(u => u.Email == login.Email && u.Lozinka == login.Lozinka);
            if (user == null)
            {
                return Unauthorized("Pogrešan email ili lozinka!");
            }

            // 2. Kreiranje Claims (podaci o korisniku koji idu u token)
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.IdKorisnika.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Uloga ?? "Korisnik") // Ako uloga nije definisana, stavi default
            };

            // 3. Generisanje tajnog ključa iz appsettings.json
            var keyString = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(keyString))
            {
                return StatusCode(500, "JWT Key nije konfigurisan na serveru.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. Kreiranje samog tokena
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1), // Token traje 24h
                signingCredentials: creds
            );

            // 5. Vraćanje tokena klijentu (Blazoru)
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                userEmail = user.Email,
                userRole = user.Uloga ?? "Korisnik"
            });
        }
    }
}