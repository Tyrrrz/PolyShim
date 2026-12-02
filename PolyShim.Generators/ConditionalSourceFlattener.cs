using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PolyShim.Generators;

internal static class ConditionalSourceFlattener
{
    public static SyntaxTree Flatten(SyntaxTree tree)
    {
        var text = tree.GetText().ToString();
        var spans = tree.GetRoot()
            .DescendantTrivia(descendIntoTrivia: true)
            .Where(trivia =>
                trivia.IsKind(SyntaxKind.DisabledTextTrivia)
                || trivia.GetStructure()
                    is IfDirectiveTriviaSyntax
                        or ElifDirectiveTriviaSyntax
                        or ElseDirectiveTriviaSyntax
                        or EndIfDirectiveTriviaSyntax
            )
            .Select(trivia => trivia.Span)
            .OrderByDescending(span => span.Start);

        foreach (var span in spans)
        {
            if (text.Length < span.End)
                continue;

            var replacement = new string(
                text.Substring(span.Start, span.Length)
                    .Select(c => c is '\r' or '\n' ? c : ' ')
                    .ToArray()
            );
            text = text.Remove(span.Start, span.Length).Insert(span.Start, replacement);
        }

        return CSharpSyntaxTree.ParseText(text, (CSharpParseOptions)tree.Options, tree.FilePath);
    }
}
