using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Repositories.DTOs;
using Repositories.Interface;
using Repositories.Models;
using Repositories.Services;
using Repositories.Utils;

namespace HeartEventAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly ITokenService _tokenSvc;
        private readonly IConfiguration _config;

        public AuthController(IUnitOfWork uow, ITokenService tokenSvc, IConfiguration config)
        {
            _uow = uow;
            _tokenSvc = tokenSvc;
            _config = config;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest req)
        {
            // simple checks
            var exists = _uow.UserRepository.Get(u => u.Username == req.Username) != null;
            if (exists)
                return BadRequest("Username already exists");

            // hash password (BCrypt recommended). For simplicity, use a salted SHA256-like fallback here.
            var hashed = PasswordHasher.Hash(req.Password);

            var user = new User
            {
                Username = req.Username,
                Password = hashed,
                FullName = req.FullName,
                Email = req.Email,
                Role = "user",
                CreatedAt = DateTime.UtcNow
            };

            await _uow.UserRepository.InsertAsync(user);
            await _uow.SaveAsync();

            var token = _tokenSvc.CreateToken(user, _config);
            return Ok(new LoginResponse { Token = token, UserId = user.Id, Username = user.Username, Role = user.Role });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public ActionResult<LoginResponse> Login([FromBody] LoginRequest req)
        {
            var user = _uow.UserRepository.Get(u => u.Username == req.Username);
            if (user == null) return Unauthorized("Invalid username or password");

            if (!PasswordHasher.Verify(req.Password, user.Password))
                return Unauthorized("Invalid username or password");

            var token = _tokenSvc.CreateToken(user, _config);
            return Ok(new LoginResponse { Token = token, UserId = user.Id, Username = user.Username, Role = user.Role });
        }
    }
}
