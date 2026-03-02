using event_maker_backend.Contracts.Auth;
using event_maker_backend.Domain.Entities;
using event_maker_backend.Domain.Enum;
using event_maker_backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace event_maker_backend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        // REGISTER

        // POST /api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest req)
        {
            var name = (req.Name ?? "").Trim();
            var email = NormalizeEmail(req.Email);
            var password = req.Password ?? "";

            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { error = "Nome é obrigatório" });
            
            if(string.IsNullOrWhiteSpace(email))
                return BadRequest(new { error = "Email é obrigatório" });

            if(password.Length < 6)
                return BadRequest(new { error = "A senha deve conter pelo menos 6 caracteres" });

            // Se o email já estiver cadastrado, retorna erro
            var exist = await _db.Users.AnyAsync(u => u.Email == email);
            if(exist) 
                return BadRequest(new { error = "Email já cadastrado" });

            var user = new User
            {
                Name = name,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),

                Role = UserRole.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var token = GenerateJwt(user);

            return Ok(new AuthResponse(token));
        }

        // POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            var email = NormalizeEmail(req.Email);
            var password = req.Password ?? "";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return BadRequest(new { error = "Email e senha são obrigatórios" });

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user is null)
                return Unauthorized(new { error = "Credenciais inválidas" });

            if (!user.IsActive)
                return Unauthorized(new { error = "Usuário desativado" });

            var ok = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!ok)
                return Unauthorized(new { error = "Credenciais inválidas" });

            var token = GenerateJwt(user);
            return Ok(new AuthResponse(token));
        }

        [Authorize]
        [HttpGet("usuario")]
        public IActionResult Usuario()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = _db.Users.FirstOrDefault(u => u.Id.ToString() == userId);

            if(user == null)
                return NotFound(new { error = "Usuário não encontrado" });

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Cargo,
                user.Email,
                user.Role
            });
        }

        // ==============================================================================================

        // Funções diversas
        private static string NormalizeEmail(string? email)
            => (email ?? "").Trim().ToLowerInvariant();

        private string GenerateJwt(User user)
        {
            var issuer = _config["Jwt:Issuer"]!;
            var audience = _config["Jwt:Audience"]!;
            var key = _config["Jwt:Key"]!;

            if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
                throw new InvalidOperationException("Jwt:Key deve ter pelo menos 32 caracteres.");

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
