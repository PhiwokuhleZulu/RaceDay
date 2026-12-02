using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Services;
using RaceDay.Data;
using RaceDay.DTOs;
using RaceDay.Models;

namespace RaceDay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly RaceDayDBContext _context;

        public EventsController(RaceDayDBContext context)
        {
            _context = context;
        }

        // ======================================================
        // Retrieveing all scheduled events with their categories
        // ======================================================
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<EventResponseDto>>> GetAllEvents()
        {
            var events = await _context.Events
                .Include(e => e.Organiser)
                .Include(e => e.Categories)
                .Select(e => new EventResponseDto
                {
                    EventID = e.EventID,
                    EventName = e.EventName,
                    Description = e.Description,
                    EventDate = e.EventDate,
                    EventTime = e.EventTime,
                    Location = e.Location,
                    Distance = e.Distance,
                    EventType = e.EventType,
                    ImageUrl = e.ImageUrl,
                    OrganiserID = e.OrganiserID,
                    OrganiserName = e.Organiser != null ? $"{e.Organiser.FirstName} {e.Organiser.LastName}" : string.Empty,
                    Categories = e.Categories.Select(c => new CategoryResponseDto
                    {
                        CategoryID = c.CategoryID,
                        EventID = c.EventID,
                        CategoryName = c.CategoryName,
                        Description = c.Description
                    }).ToList()
                })
                .ToListAsync();
            return Ok(events);
        }

        // =======================================
        // Retrieving specific event details by ID
        // =======================================
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventResponseDto>> GetEventId(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Organiser)
                .Include(e => e.Categories)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (ev == null)
                return NotFound(new { message = $"Event ID {id} not found." });

            return Ok(new EventResponseDto
            {
                EventID = ev.EventID,
                EventName = ev.EventName,
                Description = ev.Description,
                EventDate = ev.EventDate,
                EventTime = ev.EventTime,
                Location = ev.Location,
                Distance = ev.Distance,
                EventType = ev.EventType,
                ImageUrl = ev.ImageUrl,
                OrganiserID = ev.OrganiserID,
                OrganiserName = ev.Organiser != null ? $"{ev.Organiser.FirstName} {ev.Organiser.LastName}" : string.Empty,
                Categories = ev.Categories.Select(c => new CategoryResponseDto
                {
                    CategoryID = c.CategoryID,
                    EventID = c.EventID,
                    CategoryName = c.CategoryName,
                    Description = c.Description
                }).ToList()
            });
        }

        // ===================================================================
        // Creates a new event with its associated categories (Organiser only).
        // ===================================================================
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<EventResponseDto>> CreateEvent([FromBody] CreateEventDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Checking if Organiser exists and has the role of "Organiser'
            var organiser = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserID == dto.OrganiserID);

            if (organiser == null)
                return BadRequest(new { message = "Organiser user does not exist." });

            if (!string.Equals(organiser.Role?.RoleName, "Organiser", StringComparison.OrdinalIgnoreCase))
                return StatusCode(403, new {message = "Only users with the Organiser role can create events."});

            var newEvent = new Event
            {
                EventName = dto.EventName,
                Description = dto.Description,
                EventDate = dto.EventDate,
                EventTime = dto.EventTime,
                Location = dto.Location,
                Distance = dto.Distance,
                EventType = dto.EventType,
                OrganiserID = dto.OrganiserID,
                CreatedAt = DateTime.UtcNow
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEventId), new { id = newEvent.EventID }, new EventResponseDto
            {
                EventID = newEvent.EventID,
                EventName = newEvent.EventName,
                Description = newEvent.Description,
                EventDate = newEvent.EventDate,
                EventTime = newEvent.EventTime,
                Location = newEvent.Location,
                Distance = newEvent.Distance,
                EventType = newEvent.EventType,
                OrganiserID = newEvent.OrganiserID,
                OrganiserName = $"{organiser.FirstName} {organiser.LastName}"
            });
        }

        // =========================================
        // Update an existing event (Organiser only)
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] UpdateEventDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound(new { meessage = $"Event with ID {id} not found." });

            ev.EventName = dto.EventName;
            ev.Description = dto.Description;
            ev.EventDate = dto.EventDate;
            ev.EventTime = dto.EventTime;
            ev.Location = dto.Location;
            ev.Distance = dto.Distance;
            ev.EventType = dto.EventType;

            await _context.SaveChangesAsync();
            return Ok(new {message = "Event updated successfully."});
        }

        // ===========================================================
        // Deletes events and cascades its categories (Organiser only)
        // ===========================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound(new {message = $"Event with ID {id} not found."});

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Event delted successfully." });
        }

        // =======================================================
        // Retrieves all categories for a specific event by its ID
        // =======================================================
        [HttpGet("{id}/categories")]
        public async Task <ActionResult<IEnumerable<CategoryResponseDto>>> GetCategoriesForEvent(int id)
        {
            var exists = await _context.Events.AnyAsync(e => e.EventID == id);
            if (!exists)
                return NotFound(new { message = $"Event with ID {id} not found." });

            var categories = await _context.Categories
                .Where(c => c.EventID == id)
                .Select(c => new CategoryResponseDto
                {
                    CategoryID = c.CategoryID,
                    EventID = c.EventID,
                    CategoryName = c.CategoryName,
                    Description = c.Description
                })
                .ToListAsync();
            return Ok(categories);
        }

        // ==========================================
        // Adds categories to events (Organiser only)
        // ==========================================
        [HttpPost("{id}/categories")]
        public async Task<ActionResult<CategoryResponseDto>> AddCategoryToEvent(int id, [FromBody] CreateCategoryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var eventExists = await _context.Events.AnyAsync(e => e.EventID == id);
            if (!eventExists)
                return NotFound(new { message = $"Event with ID {id} not found." });

            var category = new Category
            {
                EventID = id,
                CategoryName = dto.CategoryName,
                Description = dto.Description
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return StatusCode(201, new CategoryResponseDto
            {
                CategoryID = category.CategoryID,
                EventID = category.EventID,
                CategoryName = category.CategoryName,
                Description = category.Description
            });
        }

        // ==============================================
        // Allows Organisers to upload event banner images
        // ==============================================
        [HttpPost("{id}/upload-banner")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UploadBanner(int id, IFormFile file, [FromServices] IBlobStorageService blobStorageService)
        {
            var evnt = await _context.Events.FindAsync(id);
            if (evnt == null)
                return NotFound("Event not found.");

            if (file == null || file.Length == 0)
                return BadRequest("Invalid image file.");

            var imageUrl = await blobStorageService.UploadFileAsync(file);

            // Save the Blob URL to the database entity 
            evnt.ImageUrl = imageUrl;
            await _context.SaveChangesAsync();

            return Ok(new { ImageUrl = imageUrl });
        }

    }
}
