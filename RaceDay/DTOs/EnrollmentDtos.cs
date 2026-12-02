using System.ComponentModel.DataAnnotations;

namespace RaceDay.DTOs
{
    public class CreateEnrolmentDto
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        public int CategoryID { get; set; }
    }

    public class EnrolmentResponseDto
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
}