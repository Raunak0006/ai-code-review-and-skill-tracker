namespace CodeReviewApi.Validators
{
    public class SubmissionValidator
    {
        private static readonly string[] AllowedTopics = new[]
        {
            "Check All",
            "OOP",
            "Collections",
            "LINQ",
            "Exception Handling",
            "Async Programming"
        };

        public (bool IsValid, string ErrorMessage) Validate(string code, string topic)
        {
            if (string.IsNullOrWhiteSpace(code))
                return (false, "Code cannot be empty.");

            if (code.Length > 10000)
                return (false, "Code length must not exceed 10000 characters.");

            if (string.IsNullOrWhiteSpace(topic))
                return (false, "Topic is required.");

            var normalizedTopic = topic.Trim();
            bool isValidTopic = AllowedTopics.Any(t =>
                string.Equals(t, normalizedTopic, StringComparison.OrdinalIgnoreCase));

            if (!isValidTopic)
                return (false, $"Invalid topic. Allowed topics: {string.Join(", ", AllowedTopics)}");

            return (true, string.Empty);
        }

        public string NormalizeTopic(string topic)
        {
            var trimmed = topic.Trim();
            return AllowedTopics.FirstOrDefault(t =>
                string.Equals(t, trimmed, StringComparison.OrdinalIgnoreCase)) ?? trimmed;
        }
    }
}
