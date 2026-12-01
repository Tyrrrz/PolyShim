using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PolyShim.Generator;

// Renders parameter lists from both syntax (polyfill declaration) and symbols (existing API)
// into the same canonical form, so that they can be compared by simple string equality.
// Namespaces are ignored and type parameters are replaced by their position:
// '#n' for type parameters of the containing type, '!!n' for type parameters of the method.
internal static class SignatureCanonicalizer
{
    public static string Canonicalize(
        IEnumerable<ParameterSyntax> parameters,
        IReadOnlyDictionary<string, string> typeParameters
    ) =>
        string.Join(
            ",",
            parameters.Select(p =>
            {
                var refKind = GetRefKind(p.Modifiers.Select(m => m.Text), p.Type);
                return refKind + Canonicalize(p.Type, typeParameters);
            })
        );

    public static string Canonicalize(IEnumerable<IParameterSymbol> parameters) =>
        string.Join(
            ",",
            parameters.Select(p =>
            {
                var refKind = p.RefKind switch
                {
                    RefKind.Ref => "ref ",
                    RefKind.Out => "out ",
                    RefKind.In or RefKind.RefReadOnlyParameter => "in ",
                    _ => "",
                };

                return refKind + Canonicalize(p.Type);
            })
        );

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

    private static string Canonicalize(
        TypeSyntax? type,
        IReadOnlyDictionary<string, string> typeParameters
    )
    {
        switch (type)
        {
            case null:
                return "?";

            // Nullability annotations and Nullable<T> are not distinguished
            case NullableTypeSyntax nullable:
                return Canonicalize(nullable.ElementType, typeParameters);

            case RefTypeSyntax refType:
                return Canonicalize(refType.Type, typeParameters);

            case PredefinedTypeSyntax predefined:
                return predefined.Keyword.Text;

            case IdentifierNameSyntax identifier:
                return typeParameters.TryGetValue(identifier.Identifier.Text, out var mapped)
                    ? mapped
                    : identifier.Identifier.Text;

            case GenericNameSyntax generic:
                return generic.Identifier.Text
                    + "<"
                    + string.Join(
                        ",",
                        generic.TypeArgumentList.Arguments.Select(a =>
                            Canonicalize(a, typeParameters)
                        )
                    )
                    + ">";

            case QualifiedNameSyntax qualified:
                return Canonicalize(qualified.Right, typeParameters);

            case AliasQualifiedNameSyntax aliasQualified:
                return Canonicalize(aliasQualified.Name, typeParameters);

            case ArrayTypeSyntax array:
                return Canonicalize(array.ElementType, typeParameters)
                    + string.Concat(
                        array.RankSpecifiers.Select(r => "[" + new string(',', r.Rank - 1) + "]")
                    );

            case PointerTypeSyntax pointer:
                return Canonicalize(pointer.ElementType, typeParameters) + "*";

            case TupleTypeSyntax tuple:
                return "("
                    + string.Join(
                        ",",
                        tuple.Elements.Select(e => Canonicalize(e.Type, typeParameters))
                    )
                    + ")";

            default:
                return type.ToString().Trim();
        }
    }

    private static string Canonicalize(ITypeSymbol type)
    {
        switch (type)
        {
            case ITypeParameterSymbol typeParameter:
                return (typeParameter.TypeParameterKind == TypeParameterKind.Method ? "!!" : "#")
                    + typeParameter.Ordinal;

            case IArrayTypeSymbol array:
                return Canonicalize(array.ElementType)
                    + "["
                    + new string(',', array.Rank - 1)
                    + "]";

            case IPointerTypeSymbol pointer:
                return Canonicalize(pointer.PointedAtType) + "*";

            case INamedTypeSymbol { IsTupleType: true } tuple:
                return "("
                    + string.Join(",", tuple.TupleElements.Select(e => Canonicalize(e.Type)))
                    + ")";

            case INamedTypeSymbol
            {
                OriginalDefinition.SpecialType: SpecialType.System_Nullable_T
            } nullable:
                return Canonicalize(nullable.TypeArguments[0]);

            case INamedTypeSymbol named:
            {
                var special = GetKeyword(named.SpecialType);
                if (special is not null)
                    return special;

                if (named.TypeArguments.Length == 0)
                    return named.Name;

                var builder = new StringBuilder(named.Name).Append('<');
                builder.Append(string.Join(",", named.TypeArguments.Select(Canonicalize)));
                return builder.Append('>').ToString();
            }

            default:
                return type.Name;
        }
    }

    private static string? GetKeyword(SpecialType type) =>
        type switch
        {
            SpecialType.System_Object => "object",
            SpecialType.System_Void => "void",
            SpecialType.System_Boolean => "bool",
            SpecialType.System_Char => "char",
            SpecialType.System_SByte => "sbyte",
            SpecialType.System_Byte => "byte",
            SpecialType.System_Int16 => "short",
            SpecialType.System_UInt16 => "ushort",
            SpecialType.System_Int32 => "int",
            SpecialType.System_UInt32 => "uint",
            SpecialType.System_Int64 => "long",
            SpecialType.System_UInt64 => "ulong",
            SpecialType.System_Decimal => "decimal",
            SpecialType.System_Single => "float",
            SpecialType.System_Double => "double",
            SpecialType.System_String => "string",
            _ => null,
        };
}
