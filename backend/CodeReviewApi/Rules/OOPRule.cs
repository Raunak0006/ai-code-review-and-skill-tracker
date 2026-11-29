using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace CodeReviewApi.Rules
{
    public class OOPRule : ICodeRule<CodeSubmission>
    {
        public string RuleName => "OOP Concepts";

        public FeedbackResult Evaluate(CodeSubmission submission)
        {
            var results = GetDelegates().Select(d => d(submission.Code)).ToList();
            int passed = results.Count(r => r.IsPassed);
            int total = results.Count;
            bool overallPassed = passed > total / 2;
            return new FeedbackResult(RuleName, $"OOP: {passed}/{total} checks passed", overallPassed);
        }

        public List<CodeCheckDelegate> GetDelegates()
        {
            return new List<CodeCheckDelegate>
            {
                CheckClassDeclaration,
                CheckInheritance,
                CheckConstructors,
                CheckAccessModifiers,
                CheckProperties,
                CheckMethods
            };
        }

        private FeedbackResult CheckClassDeclaration(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasClass = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Any();
            return new FeedbackResult("OOP - Class Declaration",
                hasClass ? "Code contains class declaration(s)" : "No class declarations found. Use 'class' keyword to define classes.",
                hasClass);
        }

        private FeedbackResult CheckInheritance(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasInheritance = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
                .Any(c => c.BaseList != null && c.BaseList.Types.Count > 0);
            return new FeedbackResult("OOP - Inheritance",
                hasInheritance ? "Code uses inheritance (base class or interface)" : "No inheritance found. Consider using base classes or interfaces.",
                hasInheritance);
        }

        private FeedbackResult CheckConstructors(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasConstructor = root.DescendantNodes().OfType<ConstructorDeclarationSyntax>().Any();
            return new FeedbackResult("OOP - Constructors",
                hasConstructor ? "Code has constructor(s)" : "No constructors found. Define constructors to initialize objects.",
                hasConstructor);
        }

        private FeedbackResult CheckAccessModifiers(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasModifiers = root.DescendantTokens()
                .Any(t => t.Kind() == SyntaxKind.PublicKeyword || t.Kind() == SyntaxKind.PrivateKeyword || t.Kind() == SyntaxKind.ProtectedKeyword);
            return new FeedbackResult("OOP - Access Modifiers",
                hasModifiers ? "Code uses access modifiers (public/private/protected)" : "No access modifiers found. Use public, private, or protected.",
                hasModifiers);
        }

        private FeedbackResult CheckProperties(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasProperties = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Any();
            return new FeedbackResult("OOP - Properties",
                hasProperties ? "Code has properties with getters/setters" : "No properties found. Use properties for encapsulation.",
                hasProperties);
        }

        private FeedbackResult CheckMethods(string code)
        {
            var tree = CSharpSyntaxTree.ParseText(code);
            var root = tree.GetRoot();
            var hasMethods = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Any();
            return new FeedbackResult("OOP - Methods",
                hasMethods ? "Code has method declarations" : "No method declarations found. Define methods for behavior.",
                hasMethods);
        }
    }
}
