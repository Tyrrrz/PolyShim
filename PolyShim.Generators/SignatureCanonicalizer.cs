using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PolyShim.Generators;

// Renders parameter lists from both syntax (polyfill declaration) and symbols (existing API)
// into the same canonical form, so that they can be compared by simple string equality.
// Type parameters are replaced by their position: '#n' for type parameters of the containing
// type, '!!n' for type parameters of the method.
internal static class SignatureCanonicalizer
{
    public static string? Canonicalize(
        IEnumerable<ParameterSyntax> parameters,
        IReadOnlyDictionary<string, string> typeParameters,
        SemanticModel semanticModel
    )
    {
        var result = new List<string>();
        foreach (var parameter in parameters)
        {
            var refKind = GetRefKind(parameter.Modifiers.Select(m => m.Text), parameter.Type);
            var type = parameter.Type is null
                ? null
                : Canonicalize(semanticModel.GetTypeInfo(parameter.Type).Type, typeParameters);

            if (type is null)
                return null;

            result.Add(refKind + type);
        }

        return string.Join(",", result);
    }

    public static string? Canonicalize(
        IEnumerable<IParameterSymbol> parameters,
        IReadOnlyDictionary<string, string>? typeParameters = null
    )
    {
        var result = new List<string>();
        foreach (var parameter in parameters)
        {
            var refKind = parameter.RefKind switch
            {
                RefKind.Ref => "ref ",
                RefKind.Out => "out ",
                RefKind.In or RefKind.RefReadOnlyParameter => "in ",
                _ => "",
            };
            var type = Canonicalize(parameter.Type, typeParameters);

            if (type is null)
                return null;

            result.Add(refKind + type);
        }

        return string.Join(",", result);
    }

    private static string GetRefKind(IEnumerable<string> modifiers, TypeSyntax? type)
    {
        var set = new HashSet<string>(modifiers);

        if (set.Contains("out"))
            return "out ";

        if (set.Contains("in") || (set.Contains("ref") && set.Contains("readonly")))
            return "in ";

        if (set.Contains("ref") || type is RefTypeSyntax)
            return "ref ";

        return "";
    }

    public static string? Canonicalize(
        ITypeSymbol? type,
        IReadOnlyDictionary<string, string>? typeParameters = null
    )
    {
        if (type is null || type.TypeKind == TypeKind.Error)
            return null;

        switch (type)
        {
            case ITypeParameterSymbol typeParameter:
                return typeParameters?.TryGetValue(typeParameter.Name, out var mapped) == true
                    ? mapped
                    : (typeParameter.TypeParameterKind == TypeParameterKind.Method ? "!!" : "#")
                        + typeParameter.Ordinal;

            case IDynamicTypeSymbol:
                return "global::System.Object";

            case IArrayTypeSymbol array:
            {
                var elementType = Canonicalize(array.ElementType, typeParameters);
                return elementType is null
                    ? null
                    : elementType + "[" + new string(',', array.Rank - 1) + "]";
            }

            case IPointerTypeSymbol pointer:
            {
                var pointedAtType = Canonicalize(pointer.PointedAtType, typeParameters);
                return pointedAtType is null ? null : pointedAtType + "*";
            }

            case INamedTypeSymbol { IsTupleType: true } tuple:
            {
                var elements = tuple
                    .TupleElements.Select(e => Canonicalize(e.Type, typeParameters))
                    .ToList();
                return elements.Any(e => e is null) ? null : "(" + string.Join(",", elements) + ")";
            }

            case INamedTypeSymbol named:
            {
                string name;
                if (named.ContainingType is null)
                {
                    name = GetNamespaceQualifiedMetadataName(named);
                }
                else
                {
                    var containingType = Canonicalize(named.ContainingType, typeParameters);
                    if (containingType is null)
                        return null;

                    name = containingType + "+" + named.MetadataName;
                }

                if (named.TypeArguments.Length > 0)
                {
                    var arguments = named
                        .TypeArguments.Select(a => Canonicalize(a, typeParameters))
                        .ToList();

                    if (arguments.Any(a => a is null))
                        return null;

                    name += "<" + string.Join(",", arguments) + ">";
                }

                return name;
            }

            default:
                return null;
        }
    }

    private static string GetNamespaceQualifiedMetadataName(INamedTypeSymbol type) =>
        type.ContainingNamespace.IsGlobalNamespace
            ? "global::" + type.MetadataName
            : "global::" + type.ContainingNamespace.ToDisplayString() + "." + type.MetadataName;
}
