using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Services;
using RaceDay.Data;
using RaceDay.DTOs;
using RaceDay.Models;
using System.Net;

namespace RaceDay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly RaceDayDBContext _context;

        public AuthController(RaceDayDBContext context)
        {
            _context = context;
        }

        // ========================================================
        // Authenticates a user based on the provided credentials.
        // ========================================================  
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Normalize role input 
            var normalizedRole = dto.RoleName.Trim();
            if (!normalizedRole.Equals("Organiser", StringComparison.OrdinalIgnoreCase) &&
                !normalizedRole.Equals("Participant", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Role must be either 'Organiser' or 'Participant'." });
            }

            // Check if the emails already exist
            var existingUser = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (existingUser)
                return Conflict(new { message = "An account with this email already exists." });

            // Fetch the role entity 
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName.ToLower() == normalizedRole.ToLower());

            if (role == null)
                return BadRequest(new { message = "Specified role does not exist." });

            // Hash the password securely with BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = passwordHash,
                RoleID = role.RoleID,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return StatusCode(201, new AuthResponseDto
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = role.RoleName,
                Message = "User register successfully."
            });
        }

        // =======================================================
        // Authenticates a user based on the provided credentials.
        // =======================================================
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(new AuthResponseDto
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role?.RoleName ?? "Participant",
                ProfilePictureUrl = user.ProfilePictureUrl,
                Message = "Login Successful."
            });
        }

        // ===================================
        // Uploads Participant Profile Picture 
        // ===================================
        [HttpPost("{userId}/upload-profile-picture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UploadProfilePicture(int userId, IFormFile file, [FromServices] IBlobStorageService blobStorageService)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = $"User with ID {userId} not found." });

            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Invalid image file provided." });

            // 1. Upload to Azure Blob Storage
            var imageUrl = await blobStorageService.UploadFileAsync(file);

            // 2. Save public Blob url in database
            user.ProfilePictureUrl = imageUrl;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Profile picture uploaded successfully.", profilePictureUrl = imageUrl });
        }

        // ===============================
        // Fetching a users latest profile
        // ===============================
        [HttpGet("profile/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserProfile(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            return Ok(new AuthResponseDto
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role?.RoleName ?? "Participant",
                ProfilePictureUrl = user.ProfilePictureUrl,
                Message = "Profile retrieved successfully."
            });
        }

    }
}
