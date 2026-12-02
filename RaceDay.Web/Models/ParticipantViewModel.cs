using System.ComponentModel.DataAnnotations;

namespace RaceDay.Web.Models
{
    public class ParticipantEventDiscoveryViewModel
    {
        public List<EventViewModel> Events { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string SelectedEventType { get; set; } = "all";
    }

    public class CreateEnrolmentRequestDto
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        public int CategoryID { get; set; }
    }

    public class ParticipantProfileViewModel
    {
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
    }

    public class ParticipantResultViewModel
    {
        public int ResultID { get; set; }
        public int EnrolmentID { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public TimeSpan FinishTime { get; set; }
        public int Position { get; set; }
        public DateTime CapturedDate { get; set; }
    }
}
