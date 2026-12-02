using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.Data;
using RaceDay.DTOs;
using RaceDay.Models;

namespace RaceDay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultsController : ControllerBase
    {
        private readonly RaceDayDBContext _context;

        public ResultsController(RaceDayDBContext context)
        {
            _context = context;
        }

        // ===============================================================================
        // Captures finishing time and rank for an enrolled athlete (Organiser role only).
        // ===============================================================================
        [HttpPost]
        public async Task<ActionResult<ResultResponseDto>> CaptureResult([FromBody] CaptureResultDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verify Organiser role
            var organiser = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserID == dto.CapturedByOrganiserID);

            if (organiser == null)
                return BadRequest(new { message = "Organiser not found." });

            if (!string.Equals(organiser.Role?.RoleName, "Organiser", StringComparison.OrdinalIgnoreCase))
                return StatusCode(403, new { message = "Only users with the Organiser role can capture race results." });

            // Validate Enrolment exists
            var enrolment = await _context.Enrolments
                .Include(en => en.User)
                .Include(en => en.Event)
                .Include(en => en.Category)
                .FirstOrDefaultAsync(en => en.EnrolmentID == dto.EnrolmentID);

            if (enrolment == null)
                return NotFound(new { message = "Enrolment record not found." });

            // Prevent duplicate result for the same enrolment (1:1 constraint)
            var alreadyRecorded = await _context.Results
                .AnyAsync(r => r.EnrolmentID == dto.EnrolmentID);

            if (alreadyRecorded)
                return Conflict(new { message = "A race result has already been captured for this enrolment." });

            var result = new Result
            {
                EnrolmentID = dto.EnrolmentID,
                FinishTime = dto.FinishTime,
                Position = dto.Position,
                CapturedDate = DateTime.UtcNow
            };

            _context.Results.Add(result);
            await _context.SaveChangesAsync();

            return StatusCode(201, new ResultResponseDto
            {
                ResultID = result.ResultID,
                EnrolmentID = result.EnrolmentID,
                ParticipantName = $"{enrolment.User!.FirstName} {enrolment.User.LastName}",
                EventName = enrolment.Event!.EventName,
                CategoryName = enrolment.Category!.CategoryName,
                FinishTime = result.FinishTime,
                Position = result.Position,
                CapturedDate = result.CapturedDate
            });
        }

        // ==================================================================
        // Retrieves all results captured for a specific event (Leaderboard).
        // ==================================================================
        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<IEnumerable<ResultResponseDto>>> GetResultsByEvent(int eventId)
        {
            var results = await _context.Results
                .Include(r => r.Enrolment)
                    .ThenInclude(en => en!.User)
                .Include(r => r.Enrolment)
                    .ThenInclude(en => en!.Event)
                .Include(r => r.Enrolment)
                    .ThenInclude(en => en!.Category)
                .Where(r => r.Enrolment!.EventID == eventId)
                .OrderBy(r => r.Position)
                .Select(r => new ResultResponseDto
                {
                    ResultID = r.ResultID,
                    EnrolmentID = r.EnrolmentID,
                    ParticipantName = $"{r.Enrolment!.User!.FirstName} {r.Enrolment.User.LastName}",
                    EventName = r.Enrolment.Event!.EventName,
                    CategoryName = r.Enrolment.Category!.CategoryName,
                    FinishTime = r.FinishTime,
                    Position = r.Position,
                    CapturedDate = r.CapturedDate
                })
                .ToListAsync();

            return Ok(results);
        }

        // =================================================
        // Retrieves personal race results for a participant.
        // =================================================
        [HttpGet("my/{userId}")]
        public async Task<ActionResult<IEnumerable<ResultResponseDto>>> GetMyResults(int userId)
        {
            var results = await _context.Results
                .Include(r => r.Enrolment)
                    .ThenInclude(en => en!.User)
                .Include(r => r.Enrolment)
                    .ThenInclude(en => en!.Event)
                .Include(r => r.Enrolment)
                    .ThenInclude(en => en!.Category)
                .Where(r => r.Enrolment!.UserID == userId)
                .OrderByDescending(r => r.CapturedDate)
                .Select(r => new ResultResponseDto
                {
                    ResultID = r.ResultID,
                    EnrolmentID = r.EnrolmentID,
                    ParticipantName = $"{r.Enrolment!.User!.FirstName} {r.Enrolment.User.LastName}",
                    EventName = r.Enrolment.Event!.EventName,
                    CategoryName = r.Enrolment.Category!.CategoryName,
                    FinishTime = r.FinishTime,
                    Position = r.Position,
                    CapturedDate = r.CapturedDate
                })
                .ToListAsync();

            return Ok(results);
        }
    }
}