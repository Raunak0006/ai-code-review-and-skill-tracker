namespace CodeReviewApi.Rules
{
    public class CodeReviewEngine
    {
        private readonly Dictionary<string, List<CodeCheckDelegate>> _ruleRegistry = new();

        public void RegisterRule(string topic, CodeCheckDelegate rule)
        {
            if (!_ruleRegistry.ContainsKey(topic))
                _ruleRegistry[topic] = new List<CodeCheckDelegate>();
            _ruleRegistry[topic].Add(rule);
        }

        public CodeReviewResult Evaluate(CodeSubmission submission)
        {
            var feedbacks = new List<FeedbackResult>();
            var testResults = new List<TestCaseResult>();

            // Normalize topic for lookup
            var topicKey = submission.Topic.ToLowerInvariant().Replace(" ", "");

            // Find matching rules
            List<CodeCheckDelegate>? delegates = null;
            if (topicKey == "checkall")
            {
                delegates = _ruleRegistry.Values.SelectMany(v => v).ToList();
            }
            else
            {
                foreach (var key in _ruleRegistry.Keys)
                {
                    if (key.ToLowerInvariant().Replace(" ", "") == topicKey)
                    {
                        delegates = _ruleRegistry[key];
                        break;
                    }
                }
            }

            if (delegates == null || delegates.Count == 0)
            {
                return new CodeReviewResult(0, feedbacks, testResults);
            }

            int passed = 0;
            int total = delegates.Count;

            foreach (var checkDelegate in delegates)
            {
                var result = checkDelegate(submission.Code);
                feedbacks.Add(result);

                var testCase = new TestCaseResult(
                    result.RuleName,
                    "Pass",
                    result.IsPassed ? "Pass" : "Fail",
                    result.IsPassed
                );
                testResults.Add(testCase);

                if (result.IsPassed) passed++;
            }

            int score = total > 0 ? (int)Math.Round((double)passed / total * 100) : 0;

            return new CodeReviewResult(score, feedbacks, testResults);
        }
    }
}
