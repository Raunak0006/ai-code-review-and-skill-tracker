using System.ComponentModel.DataAnnotations;

namespace CodeReviewApi.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public int StudentId { get; set; }
    }

    public class SubmissionRequestDto
    {
        [Required]
        [MaxLength(10000)]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Topic { get; set; } = string.Empty;
    }

    public class SubmissionResponseDto
    {
        public int SubmissionId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; }
        public int Score { get; set; }
        public List<TestResultDto> TestResults { get; set; } = new();
        public List<FeedbackDto> Feedbacks { get; set; } = new();
    }

    public class SubmissionListDto
    {
        public int SubmissionId { get; set; }
        public string Language { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; }
        public int Score { get; set; }
    }

    public class TestResultDto
    {
        public string TestCaseName { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public string ActualOutput { get; set; } = string.Empty;
        public bool IsPassed { get; set; }
    }

    public class FeedbackDto
    {
        public string RuleName { get; set; } = string.Empty;
        public string FeedbackMessage { get; set; } = string.Empty;
        public bool IsPassed { get; set; }
    }

    public class TopicCountDto
    {
        public string Topic { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class WeakAreaDto
    {
        public string Topic { get; set; } = string.Empty;
        public double AverageScore { get; set; }
    }

    public class ImprovementTrendDto
    {
        public string Period { get; set; } = string.Empty;
        public double AverageScore { get; set; }
    }
}
