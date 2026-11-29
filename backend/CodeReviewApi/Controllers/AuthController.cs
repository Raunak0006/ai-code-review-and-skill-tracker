using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodeReviewApi.Data;
using CodeReviewApi.DTOs;
using CodeReviewApi.Models;
using CodeReviewApi.Services;

namespace CodeReviewApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(AppDbContext context, JwtTokenService jwtTokenService)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Check if email already exists
                var existingStudent = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == dto.Email);
                if (existingStudent != null)
                    return Conflict(new { message = "Email already registered." });

                var student = new Student
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    PasswordHash = PasswordHasher.HashPassword(dto.Password)
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Registration successful." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during registration.", error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == dto.Email);
                if (student == null)
                    return Unauthorized(new { message = "Invalid email or password." });

                if (!PasswordHasher.VerifyPassword(dto.Password, student.PasswordHash))
                    return Unauthorized(new { message = "Invalid email or password." });

                var token = _jwtTokenService.GenerateToken(student);

                return Ok(new LoginResponseDto
                {
                    Token = token,
                    StudentName = student.Name,
                    StudentId = student.StudentId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during login.", error = ex.Message });
            }
        }
    }
}
