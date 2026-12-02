using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.Data;
using RaceDay.DTOs;
using RaceDay.Models;

namespace RaceDay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly RaceDayDBContext _context;

        public EnrollmentsController(RaceDayDBContext context)
        {
            _context = context;
        }

        // ===========================================================================
        // Enrol participants into events under a specific category (Participant only)
        // ===========================================================================
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EnrolmentResponseDto>> Enrol([FromBody] CreateEnrolmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1. Validate User and Participant Role
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserID == dto.UserID);

            if (user == null)
                return NotFound(new { message = "User not found." });

            if (!string.Equals(user.Role?.RoleName, "Participant", StringComparison.OrdinalIgnoreCase))
                return StatusCode(403, new { message = "Only users with the Participant role can enrol in events." });

            // 2. Validate Event
            var ev = await _context.Events.FindAsync(dto.EventID);
            if (ev == null)
                return NotFound(new { message = "Event not found." });

            // 3. Validate if Category belongs to the specified Event
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryID == dto.CategoryID && c.EventID == dto.EventID);

            if (category == null)
                return BadRequest(new { message = "Selected category does not belong to this event." });

            // 4. Check duplicate enrolment (enforcing composite unique constraint)
            var alreadyEnrolled = await _context.Enrolments
                .AnyAsync(en => en.UserID == dto.UserID && en.EventID == dto.EventID);

            if (alreadyEnrolled)
                return Conflict(new { message = "Participant is already enrolled in this event." });

            var enrolment = new Enrolment
            {
                UserID = dto.UserID,
                EventID = dto.EventID,
                CategoryID = dto.CategoryID,
                EnrolmentDate = DateTime.UtcNow
            };

            _context.Enrolments.Add(enrolment);
            await _context.SaveChangesAsync();

            return StatusCode(201, new EnrolmentResponseDto
            {
                EnrolmentID = enrolment.EnrolmentID,
                UserID = user.UserID,
                ParticipantName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                EventID = ev.EventID,
                EventName = ev.EventName,
                CategoryID = category.CategoryID,
                CategoryName = category.CategoryName,
                EnrolmentDate = enrolment.EnrolmentDate
            });
        }

        // ===========================================================================
        // Retrieve all enrolments for a specific participant
        // ===========================================================================
        [HttpGet("my/{userId}")]
        public async Task<ActionResult<IEnumerable<EnrolmentResponseDto>>> GetMyEnrolments(int userId)
        {
            var enrolments = await _context.Enrolments
                .Where(en => en.UserID == userId)
                .Include(en => en.User)
                .Include(en => en.Event)
                .Include(en => en.Category)
                .Select(en => new EnrolmentResponseDto
                {
                    EnrolmentID = en.EnrolmentID,
                    UserID = en.UserID,
                    ParticipantName = $"{en.User!.FirstName} {en.User.LastName}",
                    Email = en.User.Email,
                    EventID = en.EventID,
                    EventName = en.Event!.EventName,
                    CategoryID = en.CategoryID,
                    CategoryName = en.Category!.CategoryName,
                    EnrolmentDate = en.EnrolmentDate
                })
                .ToListAsync();

            return Ok(enrolments);
        }

        // ===========================================================================
        // Retrieve all participants enrolled in a specific event (Organiser view)
        // ===========================================================================
        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<IEnumerable<EnrolmentResponseDto>>> GetEventEnrolments(int eventId)
        {
            var exists = await _context.Events.AnyAsync(e => e.EventID == eventId);
            if (!exists)
                return NotFound(new { message = $"Event with ID {eventId} not found." });

            var enrolments = await _context.Enrolments
                .Where(en => en.EventID == eventId)
                .Include(en => en.User)
                .Include(en => en.Event)
                .Include(en => en.Category)
                .Select(en => new EnrolmentResponseDto
                {
                    EnrolmentID = en.EnrolmentID,
                    UserID = en.UserID,
                    ParticipantName = $"{en.User!.FirstName} {en.User.LastName}",
                    Email = en.User.Email,
                    EventID = en.EventID,
                    EventName = en.Event!.EventName,
                    CategoryID = en.CategoryID,
                    CategoryName = en.Category!.CategoryName,
                    EnrolmentDate = en.EnrolmentDate
                })
                .ToListAsync();

            return Ok(enrolments);
        }
    }
}