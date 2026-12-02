using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RaceDay.Models
{
    public class Enrolment
    {
        [Key]
        public int EnrolmentID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        public int CategoryID { get; set; } 

        public DateTime EnrolmentDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey(nameof(UserID))]
        public User? User { get; set; }

        [ForeignKey(nameof(EventID))]
        public Event? Event { get; set; }

        [ForeignKey(nameof(CategoryID))]
        public Category? Category { get; set; }
        public Result? Result { get; set; }
    }
}
