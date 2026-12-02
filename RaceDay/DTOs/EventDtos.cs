using System.ComponentModel.DataAnnotations;

namespace RaceDay.DTOs
{
    public class CreateEventDto
    {
        [Required]
        [MaxLength(150)]
        public string EventName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public TimeSpan EventTime { get; set; }

        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(0.1, 1000.0, ErrorMessage = "Distance must be greater than 0.")]
        public decimal Distance { get; set; }

        [Required]
        [RegularExpression("^(run|walk|cycle)$", ErrorMessage = "EventType must be 'run', 'walk', or 'cycle'.")]
        public string EventType { get; set; } = string.Empty;

        [Required]
        public int OrganiserID { get; set; }
    }

    public class UpdateEventDto
    {
        [Required]
        [MaxLength(150)]
        public string EventName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public TimeSpan EventTime { get; set; }

        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(0.1, 1000.0)]
        public decimal Distance { get; set; }

        [Required]
        [RegularExpression("^(run|walk|cycle)$", ErrorMessage = "EventType must be 'run', 'walk', or 'cycle'.")]
        public string EventType { get; set; } = string.Empty;
    }

    public class EventResponseDto
    {
        public int EventID { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EventDate { get; set; }
        public TimeSpan EventTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal Distance { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int OrganiserID { get; set; } 
        public string OrganiserName { get; set; } = string.Empty;
        public List<CategoryResponseDto> Categories { get; set; } = new();

    }
}
