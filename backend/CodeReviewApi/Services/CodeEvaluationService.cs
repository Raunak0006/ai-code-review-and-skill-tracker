using CodeReviewApi.Rules;

namespace CodeReviewApi.Services
{
    public class CodeEvaluationService
    {
        public CodeReviewResult EvaluateSubmission(string code, string topic, string language = "C#")
        {
            var submission = new CodeSubmission
            {
                Code = code,
                Topic = topic,
                Language = language
            };

            // Create engine with delegates
            var engine = new CodeReviewEngine();

            // Create rule instances
            var oopRule = new OOPRule();
            var collectionsRule = new CollectionsRule();
            var linqRule = new LinqRule();
            var exceptionRule = new ExceptionHandlingRule();
            var asyncRule = new AsyncProgrammingRule();

            // Register OOP delegates
            foreach (var d in oopRule.GetDelegates())
                engine.RegisterRule("OOP", d);

            // Register Collections delegates
            foreach (var d in collectionsRule.GetDelegates())
                engine.RegisterRule("Collections", d);

            // Register LINQ delegates
            foreach (var d in linqRule.GetDelegates())
                engine.RegisterRule("LINQ", d);

            // Register Exception Handling delegates
            foreach (var d in exceptionRule.GetDelegates())
                engine.RegisterRule("Exception Handling", d);

            // Register Async Programming delegates
            foreach (var d in asyncRule.GetDelegates())
                engine.RegisterRule("Async Programming", d);

            // Run the engine
            var engineResult = engine.Evaluate(submission);

            // Also run via generic EvaluationService for the matched rule
            var evalService = new EvaluationService<CodeSubmission>();
            var topicLower = topic.ToLowerInvariant().Replace(" ", "");

            if (topicLower == "checkall")
            {
                evalService.AddRule(oopRule);
                evalService.AddRule(collectionsRule);
                evalService.AddRule(linqRule);
                evalService.AddRule(exceptionRule);
                evalService.AddRule(asyncRule);
            }
            else if (topicLower == "oop") evalService.AddRule(oopRule);
            else if (topicLower == "collections") evalService.AddRule(collectionsRule);
            else if (topicLower == "linq") evalService.AddRule(linqRule);
            else if (topicLower == "exceptionhandling") evalService.AddRule(exceptionRule);
            else if (topicLower == "asyncprogramming") evalService.AddRule(asyncRule);

            // Run generic evaluation (supplemental)
            var genericResults = evalService.RunAll(submission);

            // Combine: engine result is primary; add generic summary feedbacks that aren't duplicates
            var allFeedbacks = new List<FeedbackResult>(engineResult.Feedbacks);
            foreach (var gr in genericResults)
            {
                if (!allFeedbacks.Any(f => f.RuleName == gr.RuleName))
                    allFeedbacks.Add(gr);
            }

            return new CodeReviewResult(engineResult.Score, allFeedbacks, engineResult.TestResults);
        }
    }
}
