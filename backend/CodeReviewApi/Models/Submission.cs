using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeReviewApi.Models
{
    public class Submission
    {
        [Key]
        public int SubmissionId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [Required]
        public string Code { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Language { get; set; } = "C#";

        [Required]
        [MaxLength(100)]
        public string Topic { get; set; } = string.Empty;

        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;

        public int Score { get; set; }

        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
