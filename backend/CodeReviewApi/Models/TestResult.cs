using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeReviewApi.Models
{
    public class TestResult
    {
        [Key]
        public int TestResultId { get; set; }

        [Required]
        public int SubmissionId { get; set; }

        [ForeignKey("SubmissionId")]
        public Submission Submission { get; set; } = null!;

        [MaxLength(200)]
        public string TestCaseName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ExpectedOutput { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ActualOutput { get; set; } = string.Empty;

        public bool IsPassed { get; set; }
    }
}
