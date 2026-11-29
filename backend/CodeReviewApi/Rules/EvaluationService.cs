namespace CodeReviewApi.Rules
{
    public class EvaluationService<T> where T : class
    {
        private readonly List<ICodeRule<T>> _rules = new();

        public void AddRule(ICodeRule<T> rule) => _rules.Add(rule);

        public List<FeedbackResult> RunAll(T input) =>
            _rules.Select(r => r.Evaluate(input)).ToList();
    }
}
