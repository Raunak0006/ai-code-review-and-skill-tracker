using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace CodeReviewApi.Rules
{
    public class CollectionsRule : ICodeRule<CodeSubmission>
    {
        public string RuleName => "Collections";

        public FeedbackResult Evaluate(CodeSubmission submission)
        {
            var results = GetDelegates().Select(d => d(submission.Code)).ToList();
            int passed = results.Count(r => r.IsPassed);
            int total = results.Count;
            bool overallPassed = passed > total / 2;
            return new FeedbackResult(RuleName, $"Collections: {passed}/{total} checks passed", overallPassed);
        }

        public List<CodeCheckDelegate> GetDelegates()
        {
            return new List<CodeCheckDelegate>
            {
                CheckGenericCollections,
                CheckLoops,
                CheckInitialization,
                CheckCollectionMethods
            };
        }

        private FeedbackResult CheckGenericCollections(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasGenericCollections = root.DescendantNodes().OfType<GenericNameSyntax>()
                .Any(g =>
                {
                    var name = g.Identifier.Text;
                    return name == "List" || name == "Dictionary" || name == "HashSet" ||
                           name == "Queue" || name == "Stack" || name == "LinkedList" ||
                           name == "SortedList" || name == "SortedDictionary" || name == "SortedSet";
                });
            return new FeedbackResult("Collections - Generic Collections",
                hasGenericCollections ? "Code uses generic collections (List<T>, Dictionary, etc.)" : "No generic collections found. Use List<T>, Dictionary<K,V>, etc.",
                hasGenericCollections);
        }

        private FeedbackResult CheckLoops(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasForEach = root.DescendantNodes().OfType<ForEachStatementSyntax>().Any();
            var hasFor = root.DescendantNodes().OfType<ForStatementSyntax>().Any();
            bool hasLoops = hasForEach || hasFor;
            return new FeedbackResult("Collections - Loops",
                hasLoops ? "Code uses foreach/for loops with collections" : "No foreach/for loops found. Use loops to iterate collections.",
                hasLoops);
        }

        private FeedbackResult CheckInitialization(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasInit = root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>()
                .Any(o => o.Type is GenericNameSyntax gns &&
                    (gns.Identifier.Text == "List" || gns.Identifier.Text == "Dictionary" ||
                     gns.Identifier.Text == "HashSet" || gns.Identifier.Text == "Queue" ||
                     gns.Identifier.Text == "Stack"));
            // Also check collection initializer syntax
            var hasCollectionInit = root.DescendantNodes().OfType<InitializerExpressionSyntax>().Any();
            bool initialized = hasInit || hasCollectionInit;
            return new FeedbackResult("Collections - Initialization",
                initialized ? "Code properly initializes collections" : "No collection initialization found. Initialize collections with 'new'.",
                initialized);
        }

        private FeedbackResult CheckCollectionMethods(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var methodNames = new[] { "Add", "Remove", "Contains", "Clear", "Insert", "RemoveAt", "AddRange", "Find", "FindAll", "IndexOf", "Count" };
            var hasCollectionMethods = root.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Any(inv =>
                {
                    if (inv.Expression is MemberAccessExpressionSyntax memberAccess)
                        return methodNames.Contains(memberAccess.Name.Identifier.Text);
                    return false;
                });
            return new FeedbackResult("Collections - Methods",
                hasCollectionMethods ? "Code uses collection methods (Add, Remove, Contains, etc.)" : "No collection methods found. Use Add, Remove, Contains, etc.",
                hasCollectionMethods);
        }
    }
}
