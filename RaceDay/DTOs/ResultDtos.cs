using System.ComponentModel.DataAnnotations;

namespace RaceDay.DTOs
{
    public class CaptureResultDto
    {
        [Required]
        public int EnrolmentID { get; set; }

        [Required]
        public TimeSpan FinishTime { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Position must be greater than 0.")]
        public int Position { get; set; }

        [Required]
        public int CapturedByOrganiserID { get; set; }
    }

    public class ResultResponseDto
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
