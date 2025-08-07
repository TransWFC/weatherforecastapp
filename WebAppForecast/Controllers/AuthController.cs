using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAppForeCast.Models;
using WebAppForeCast.Services;

namespace WebAppForeCast.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly UserService _userService;
        private readonly Logservice _logService;

        public AuthController(
            IConfiguration configuration, 
            UserService userService,
            Logservice logService)
        {
            _configuration = configuration;
            _userService = userService;
            _logService = logService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                await _logService.LogAsync("INFORMATION", $"Intento de registro para usuario: {request.Username}");

                if (string.IsNullOrEmpty(request.Username) 
                        || string.IsNullOrEmpty(request.Password)
                        || string.IsNullOrEmpty(request.Role))
                {
                    await _logService.LogAsync("WARNING", "Intento de registro con datos incompletos");
                    return BadRequest("Username, Password and Role values are required");
                }

                if (!EmailValidator.IsValid(request.Email))
                {
                    await _logService.LogAsync("WARNING", $"Intento de registro con formato de email inválido: {request.Email}");
                    return BadRequest("Invalid email format.");
                }

                if (!PasswordValidator.IsValid(request.Password))
                {
                    await _logService.LogAsync("WARNING", "Intento de registro con contraseña que no cumple los requisitos");
                    return BadRequest("Password must be at least 5 characters long, contain at least one uppercase letter, one lowercase letter, and one number.");
                }

                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    Role = string.IsNullOrEmpty(request.Role) ? "User" : request.Role,
                };

                var createdUser = await _userService.CreateUserAsync(user, request.Password);
                if (createdUser == null)
                {
                    await _logService.LogAsync("WARNING", $"Intento de registro para usuario existente: {request.Username}");
                    return BadRequest("User already exists");
                }

                await _logService.LogAsync("INFORMATION", $"Usuario registrado exitosamente: {request.Username}");
                return Ok(new { message = "User created Successfully" });
            }
            catch (Exception ex)
            {
                await _logService.LogAsync("ERROR", $"Error durante el registro de usuario: {request.Username}", ex);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                await _logService.LogAsync("INFORMATION", $"Intento de login para usuario: {request.Username}");

                var jwtSettings = _configuration.GetSection("Jwt");
                var jwtKey = jwtSettings.GetValue<string>("Key");
                var jwtIssuer = jwtSettings.GetValue<string>("Issuer");
                var jwtAudience = jwtSettings.GetValue<string>("Audience");

                if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    await _logService.LogAsync("WARNING", "Intento de login con credenciales incompletas");
                    return BadRequest("Username and password are required.");
                }

                var user = await _userService.GetUserByUserNameAsync(request.Username);

                if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
                {
                    await _logService.LogAsync("WARNING", $"Intento de login fallido para usuario: {request.Username}");
                    return Unauthorized("Invalid username or password.");
                }

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: jwtIssuer,
                    audience: jwtAudience,
                    claims: new[]
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, user.Role)
                    },
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: creds);

                await _logService.LogAsync("INFORMATION", $"Login exitoso para usuario: {request.Username}");
                return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
            }
            catch (Exception ex)
            {
                await _logService.LogAsync("ERROR", $"Error durante el login de usuario: {request.Username}", ex);
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public string Role { get; set; } = "User"; // Default role is User
    }

    public class RegisterRequest : LoginRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}

