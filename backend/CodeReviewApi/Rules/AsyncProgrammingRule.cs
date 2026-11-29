using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace CodeReviewApi.Rules
{
    public class AsyncProgrammingRule : ICodeRule<CodeSubmission>
    {
        public string RuleName => "Async Programming";

        public FeedbackResult Evaluate(CodeSubmission submission)
        {
            var results = GetDelegates().Select(d => d(submission.Code)).ToList();
            int passed = results.Count(r => r.IsPassed);
            int total = results.Count;
            bool overallPassed = passed > total / 2;
            return new FeedbackResult(RuleName, $"Async Programming: {passed}/{total} checks passed", overallPassed);
        }

        public List<CodeCheckDelegate> GetDelegates()
        {
            return new List<CodeCheckDelegate>
            {
                CheckAsyncModifier,
                CheckAwaitKeyword,
                CheckTaskReturnType,
                CheckAsyncNaming,
                CheckConfigureAwaitOrCancellation
            };
        }

        private FeedbackResult CheckAsyncModifier(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasAsync = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Any(m => m.Modifiers.Any(mod => mod.Kind() == SyntaxKind.AsyncKeyword));
            return new FeedbackResult("Async - Async Modifier",
                hasAsync ? "Code uses async modifier" : "No async modifier found. Mark methods as 'async' for asynchronous operations.",
                hasAsync);
        }

        private FeedbackResult CheckAwaitKeyword(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasAwait = root.DescendantNodes().OfType<AwaitExpressionSyntax>().Any();
            return new FeedbackResult("Async - Await Keyword",
                hasAwait ? "Code uses await keyword" : "No await keyword found. Use 'await' to asynchronously wait for tasks.",
                hasAwait);
        }

        private FeedbackResult CheckTaskReturnType(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasTaskReturn = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Any(m =>
                {
                    var returnType = m.ReturnType.ToString();
                    return returnType.Contains("Task") || returnType.Contains("ValueTask");
                });
            return new FeedbackResult("Async - Task Return Type",
                hasTaskReturn ? "Code returns Task or Task<T>" : "No Task return types found. Async methods should return Task or Task<T>.",
                hasTaskReturn);
        }

        private FeedbackResult CheckAsyncNaming(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasAsyncNaming = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Any(m => m.Identifier.Text.EndsWith("Async"));
            return new FeedbackResult("Async - Naming Convention",
                hasAsyncNaming ? "Code uses async method naming convention (Async suffix)" : "No Async suffix in method names. Name async methods with 'Async' suffix.",
                hasAsyncNaming);
        }

        private FeedbackResult CheckConfigureAwaitOrCancellation(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasConfigureAwait = root.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Any(inv =>
                {
                    if (inv.Expression is MemberAccessExpressionSyntax memberAccess)
                        return memberAccess.Name.Identifier.Text == "ConfigureAwait";
                    return false;
                });
            var hasCancellationToken = root.DescendantNodes().OfType<ParameterSyntax>()
                .Any(p => p.Type?.ToString().Contains("CancellationToken") == true);
            // Also check for CancellationToken usage in code text
            bool hasCancellation = hasCancellationToken || code.Contains("CancellationToken");
            bool result = hasConfigureAwait || hasCancellation;
            return new FeedbackResult("Async - ConfigureAwait/CancellationToken",
                result ? "Code uses ConfigureAwait or CancellationToken" : "No ConfigureAwait or CancellationToken found. Consider using these for proper async patterns.",
                result);
        }
    }
}
