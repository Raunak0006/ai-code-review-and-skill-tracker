using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace CodeReviewApi.Rules
{
    public class LinqRule : ICodeRule<CodeSubmission>
    {
        public string RuleName => "LINQ";

        public FeedbackResult Evaluate(CodeSubmission submission)
        {
            var results = GetDelegates().Select(d => d(submission.Code)).ToList();
            int passed = results.Count(r => r.IsPassed);
            int total = results.Count;
            bool overallPassed = passed > total / 2;
            return new FeedbackResult(RuleName, $"LINQ: {passed}/{total} checks passed", overallPassed);
        }

        public List<CodeCheckDelegate> GetDelegates()
        {
            return new List<CodeCheckDelegate>
            {
                CheckLinqMethods,
                CheckLambdaExpressions,
                CheckLinqNamespace,
                CheckQuerySyntax
            };
        }

        private FeedbackResult CheckLinqMethods(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var linqMethods = new[] { "Where", "Select", "OrderBy", "OrderByDescending", "GroupBy", "First", "FirstOrDefault", "Last", "LastOrDefault", "Any", "All", "Count", "Sum", "Average", "Min", "Max", "Distinct", "Skip", "Take", "ToList", "ToArray", "ToDictionary", "Aggregate", "SelectMany", "Zip" };
            var hasLinqMethods = root.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Any(inv =>
                {
                    if (inv.Expression is MemberAccessExpressionSyntax memberAccess)
                        return linqMethods.Contains(memberAccess.Name.Identifier.Text);
                    return false;
                });
            return new FeedbackResult("LINQ - Methods",
                hasLinqMethods ? "Code uses LINQ methods (.Where, .Select, .OrderBy, etc.)" : "No LINQ methods found. Use .Where(), .Select(), .OrderBy(), etc.",
                hasLinqMethods);
        }

        private FeedbackResult CheckLambdaExpressions(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasLambda = root.DescendantNodes().OfType<SimpleLambdaExpressionSyntax>().Any() ||
                            root.DescendantNodes().OfType<ParenthesizedLambdaExpressionSyntax>().Any();
            return new FeedbackResult("LINQ - Lambda Expressions",
                hasLambda ? "Code uses lambda expressions" : "No lambda expressions found. Use => syntax for LINQ queries.",
                hasLambda);
        }

        private FeedbackResult CheckLinqNamespace(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasLinqUsing = root.DescendantNodes().OfType<UsingDirectiveSyntax>()
                .Any(u => u.ToString().Contains("System.Linq"));
            // Also check if code contains System.Linq in any form
            bool hasLinq = hasLinqUsing || code.Contains("System.Linq");
            return new FeedbackResult("LINQ - Namespace",
                hasLinq ? "Code references System.Linq namespace" : "System.Linq namespace not found. Add 'using System.Linq;'.",
                hasLinq);
        }

        private FeedbackResult CheckQuerySyntax(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasQuerySyntax = root.DescendantNodes().OfType<QueryExpressionSyntax>().Any();
            // Also check method syntax as alternative
            var hasMethodSyntax = root.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Any(inv =>
                {
                    if (inv.Expression is MemberAccessExpressionSyntax memberAccess)
                    {
                        var name = memberAccess.Name.Identifier.Text;
                        return name == "Where" || name == "Select" || name == "OrderBy" || name == "GroupBy";
                    }
                    return false;
                });
            bool hasSyntax = hasQuerySyntax || hasMethodSyntax;
            return new FeedbackResult("LINQ - Query/Method Syntax",
                hasSyntax ? "Code uses query syntax (from...select) or method syntax" : "No LINQ query or method syntax found.",
                hasSyntax);
        }
    }
}
