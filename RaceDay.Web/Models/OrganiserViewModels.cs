using System.ComponentModel.DataAnnotations;

namespace RaceDay.Web.Models
{
    public class CategoryViewModel
    {
        public int CategoryID { get; set; }
        public int EventID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
    public class EventViewModel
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
        public List<CategoryViewModel> Categories { get; set; } = new();
    
    }

    public class EditEventViewModel
    {
        public int EventID { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        public string EventName { get; set; } = string.Empty;
        public string? Description { get; set; }

        [Required(ErrorMessage = "Event date is required")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Event time is required")]
        public TimeSpan EventTime { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Distance is required.")]
        [Range(0.1, 1000.0, ErrorMessage = "Distance must be greater than 0")]
        public decimal Distance { get; set; }

        [Required]
        public string EventType { get; set; } = string.Empty;
        public string? ExistingImageUrl { get; set; }
        public IFormFile? BannerImage { get; set; }
    }

    public class CreateEventViewModel
    {
        [Required(ErrorMessage = "Event name is required")]
        public string EventName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Event date is required")]
        public DateTime EventDate { get; set; } = DateTime.Today.AddDays(7);

        [Required(ErrorMessage = "Start time is required")]
        public TimeSpan EventTime { get; set; } = new TimeSpan(7, 0, 0);

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Distance is required")]
        [Range(0.1, 1000.0, ErrorMessage = "Distance must be greater than 0")]
        public decimal Distance { get; set; }

        [Required]
        public string EventType { get; set; } = "run";
        public int OrganiserID { get; set; }

    }

    public class OrganiserDashboardViewModel
    {
        public int TotalEventsCreated { get; set; }
        public int UpcomingEventsCount { get; set; }
        public List<EventViewModel> OrganiserEvents { get; set; } = new();
    }

    public class CreateCategoryViewModel
    {
        [Required(ErrorMessage = "Category name is required.")]
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class EnrolmentViewModel
    {
        public int EnrolmentID { get; set; }
        public int UserID { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int EventID { get; set; }
        public string EventName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public DateTime EnrolmentDate { get; set; }
    }

    public class CaptureResultViewModel
    {
        [Required]
        public int EnrolmentID { get; set; }
        [Required(ErrorMessage = "Finish time is required.")]
        public TimeSpan FinishTime { get; set; }

        [Required(ErrorMessage = "Position is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Position must be at least 1.")]
        public int Position { get; set; }
        public int CapturedByOrganiserID { get; set; }
    }
}
