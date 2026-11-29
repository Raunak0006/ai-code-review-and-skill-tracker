using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeReviewApi.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        [Required]
        public int SubmissionId { get; set; }

        [ForeignKey("SubmissionId")]
        public Submission Submission { get; set; } = null!;

        [MaxLength(200)]
        public string RuleName { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string FeedbackMessage { get; set; } = string.Empty;

        public bool IsPassed { get; set; }
    }
}
