namespace CodeReviewApi.Rules
{
    // Records (immutable result types)
    public record FeedbackResult(string RuleName, string FeedbackMessage, bool IsPassed);
    public record TestCaseResult(string TestCaseName, string ExpectedOutput, string ActualOutput, bool IsPassed);
    public record CodeReviewResult(int Score, List<FeedbackResult> Feedbacks, List<TestCaseResult> TestResults);

    // Generic Interface
    public interface ICodeRule<T> where T : class
    {
        string RuleName { get; }
        FeedbackResult Evaluate(T submission);
    }

    // Delegate
    public delegate FeedbackResult CodeCheckDelegate(string code);

    // CodeSubmission class
    public class CodeSubmission
    {
        public string Code { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Language { get; set; } = "C#";
    }
}
