using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Api.DTOs;
using SocialNetwork.Api.Helpers;
using SocialNetwork.Api.Repositories.Interfaces;

namespace SocialNetwork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        #region Fields
        private readonly IUserRepository _userRepo;
        private readonly JwtHelper _jwt;

        public AuthController(IUserRepository userRepo, JwtHelper jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
        }
        #endregion

        #region Handle Functions
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (await _userRepo.EmailExistsAsync(dto.Email))
                return BadRequest(new { message = "Email already in use." });

            if (await _userRepo.UsernameExistsAsync(dto.Username))
                return BadRequest(new { message = "Username already taken." });

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _userRepo.CreateAsync(user);

            return Ok(new AuthResponseDto
            {
                Token = _jwt.GenerateToken(user),
                User = Mapper.ToDto(user)
            });
        }

        
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);

            if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid credentials." });

            return Ok(new AuthResponseDto
            {
                Token = _jwt.GenerateToken(user),
                User = Mapper.ToDto(user)
            });
        }
        #endregion
    }
}
