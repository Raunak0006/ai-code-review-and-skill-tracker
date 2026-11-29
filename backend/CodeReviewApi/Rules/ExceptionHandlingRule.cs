using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace CodeReviewApi.Rules
{
    public class ExceptionHandlingRule : ICodeRule<CodeSubmission>
    {
        public string RuleName => "Exception Handling";

        public FeedbackResult Evaluate(CodeSubmission submission)
        {
            var results = GetDelegates().Select(d => d(submission.Code)).ToList();
            int passed = results.Count(r => r.IsPassed);
            int total = results.Count;
            bool overallPassed = passed > total / 2;
            return new FeedbackResult(RuleName, $"Exception Handling: {passed}/{total} checks passed", overallPassed);
        }

        public List<CodeCheckDelegate> GetDelegates()
        {
            return new List<CodeCheckDelegate>
            {
                CheckTryCatch,
                CheckSpecificExceptions,
                CheckFinallyBlocks,
                CheckThrowStatements,
                CheckCustomExceptions
            };
        }

        private FeedbackResult CheckTryCatch(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasTryCatch = root.DescendantNodes().OfType<TryStatementSyntax>().Any();
            return new FeedbackResult("Exception Handling - Try-Catch",
                hasTryCatch ? "Code has try-catch blocks" : "No try-catch blocks found. Use try-catch for error handling.",
                hasTryCatch);
        }

        private FeedbackResult CheckSpecificExceptions(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var catchClauses = root.DescendantNodes().OfType<CatchClauseSyntax>().ToList();
            var hasSpecific = catchClauses.Any(c => c.Declaration != null);
            return new FeedbackResult("Exception Handling - Specific Exceptions",
                hasSpecific ? "Code catches specific exceptions (not bare catch)" : "No specific exception catching found. Catch specific exceptions like ArgumentException, InvalidOperationException.",
                hasSpecific);
        }

        private FeedbackResult CheckFinallyBlocks(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasFinally = root.DescendantNodes().OfType<FinallyClauseSyntax>().Any();
            return new FeedbackResult("Exception Handling - Finally Blocks",
                hasFinally ? "Code has finally blocks" : "No finally blocks found. Use finally for cleanup code.",
                hasFinally);
        }

        private FeedbackResult CheckThrowStatements(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasThrow = root.DescendantNodes().OfType<ThrowStatementSyntax>().Any() ||
                           root.DescendantNodes().OfType<ThrowExpressionSyntax>().Any();
            return new FeedbackResult("Exception Handling - Throw Statements",
                hasThrow ? "Code uses throw or throw ex" : "No throw statements found. Use throw to signal errors.",
                hasThrow);
        }

        private FeedbackResult CheckCustomExceptions(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasCustomException = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
                .Any(c => c.BaseList != null &&
                    c.BaseList.Types.Any(t => t.ToString().Contains("Exception")));
            return new FeedbackResult("Exception Handling - Custom Exceptions",
                hasCustomException ? "Code defines custom exception classes" : "No custom exception classes found. Create classes that extend Exception.",
                hasCustomException);
        }
    }
}
