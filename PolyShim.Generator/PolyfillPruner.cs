using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace PolyShim.Generator;

// Removes declarations from a polyfill source file if the API they polyfill is already
// available in the compilation. The target API is inferred from the declaration itself:
//
// - Type declaration: the type's full name.
//   - Static classes whose type already exists are treated as partial: the declaration is only
//     removed if every public member already exists (some polyfills, e.g. RuntimeHelpers,
//     add members to existing types by shadowing them).
// - Member of an extension block: the receiver type, plus the member's name, kind and signature.
//   Unresolvable receivers (e.g. arrays) are never pruned.
//
// Anything that can't be matched is kept, so the failure mode is emitting a redundant polyfill.
internal static class PolyfillPruner
{
    private static readonly Dictionary<string, string> PredefinedTypes = new()
    {
        ["bool"] = "Boolean",
        ["byte"] = "Byte",
        ["sbyte"] = "SByte",
        ["short"] = "Int16",
        ["ushort"] = "UInt16",
        ["int"] = "Int32",
        ["uint"] = "UInt32",
        ["long"] = "Int64",
        ["ulong"] = "UInt64",
        ["char"] = "Char",
        ["float"] = "Single",
        ["double"] = "Double",
        ["decimal"] = "Decimal",
        ["string"] = "String",
        ["object"] = "Object",
    };

    public static string? Prune(SyntaxTree tree, Compilation compilation)
    {
        var sourceTree = tree;
        if (!compilation.ContainsSyntaxTree(tree))
        {
            var parseOptions = compilation
                .SyntaxTrees.Select(t => t.Options)
                .OfType<CSharpParseOptions>()
                .FirstOrDefault()
                ?? (CSharpParseOptions)tree.Options;
            sourceTree = CSharpSyntaxTree.ParseText(tree.GetText(), parseOptions, tree.FilePath);
        }

        var root = (CompilationUnitSyntax)sourceTree.GetRoot();

        var sourceCompilation = compilation.ContainsSyntaxTree(sourceTree)
            ? compilation
            : compilation.AddSyntaxTrees(sourceTree);
        var walker = new Walker(compilation, sourceCompilation.GetSemanticModel(sourceTree));
        walker.VisitMembers(
            root.Members,
            "",
            root.Usings.Select(Walker.GetUsedNamespace).OfType<string>().ToList()
        );

        return walker.Apply(sourceTree);
    }

    private sealed class Walker(Compilation compilation, SemanticModel semanticModel)
    {
        private readonly List<TextSpan> _removals = [];
        private int _kept;

        public string? Apply(SyntaxTree tree)
        {
            if (_kept == 0)
                return null;

            var text = tree.GetText().ToString();
            foreach (var span in _removals.OrderByDescending(s => s.Start))
                text = text.Remove(span.Start, span.Length);

            return text;
        }

        public void VisitMembers(
            SyntaxList<MemberDeclarationSyntax> members,
            string ns,
            IReadOnlyList<string> usings
        )
        {
            foreach (var member in members)
            {
                switch (member)
                {
                    case BaseNamespaceDeclarationSyntax @namespace:
                        VisitMembers(
                            @namespace.Members,
                            ns.Length == 0
                                ? @namespace.Name.ToString()
                                : ns + "." + @namespace.Name,
                            usings
                                .Concat(@namespace.Usings.Select(GetUsedNamespace).OfType<string>())
                                .ToList()
                        );
                        break;

                    case ClassDeclarationSyntax @class
                        when @class.Members.OfType<ExtensionBlockDeclarationSyntax>().Any():
                        PruneExtensionContainer(@class, ns, usings);
                        break;

                    case BaseTypeDeclarationSyntax
                    or DelegateDeclarationSyntax:
                        PruneType(member, ns);
                        break;

                    default:
                        _kept++;
                        break;
                }
            }
        }

        public static string? GetUsedNamespace(UsingDirectiveSyntax directive) =>
            directive.Alias is null && directive.StaticKeyword.IsKind(SyntaxKind.None)
                ? directive.NamespaceOrType.ToString()
                : null;

        private void PruneType(MemberDeclarationSyntax declaration, string ns)
        {
            var (name, typeParameters) = declaration switch
            {
                BaseTypeDeclarationSyntax t => (
                    t.Identifier.Text,
                    (t as TypeDeclarationSyntax)?.TypeParameterList
                ),
                DelegateDeclarationSyntax d => (d.Identifier.Text, d.TypeParameterList),
                _ => (null, null),
            };

            if (name is null)
            {
                _kept++;
                return;
            }

            var arity = typeParameters?.Parameters.Count ?? 0;
            var type = FindType(ns.Length == 0 ? name : ns + "." + name, arity);

            if (type is null)
            {
                _kept++;
                return;
            }

            if (
                declaration is ClassDeclarationSyntax @class
                && @class.Modifiers.Any(m => m.IsKind(SyntaxKind.StaticKeyword))
            )
            {
                var typeParameterMap = (typeParameters?.Parameters ?? [])
                    .Select((p, i) => (p.Identifier.Text, i))
                    .ToDictionary(p => p.Item1, p => "#" + p.Item2);

                var members = @class
                    .Members.Where(m =>
                        m.Modifiers.Any(x => x.IsKind(SyntaxKind.PublicKeyword))
                        && m is MethodDeclarationSyntax or PropertyDeclarationSyntax
                    )
                    .ToList();

                if (members.Any(m => !MemberExists(type, m, typeParameterMap)))
                {
                    _kept++;
                    return;
                }
            }

            _removals.Add(declaration.FullSpan);
        }

        private void PruneExtensionContainer(
            ClassDeclarationSyntax container,
            string ns,
            IReadOnlyList<string> usings
        )
        {
            var removals = new List<TextSpan>();
            var keptBlocks = 0;

            foreach (var block in container.Members.OfType<ExtensionBlockDeclarationSyntax>())
            {
                var (receiver, typeParameterMap) = ResolveReceiver(block, ns, usings);

                var keptMembers = 0;
                var memberRemovals = new List<TextSpan>();

                foreach (var member in block.Members)
                {
                    if (receiver is not null && MemberExists(receiver, member, typeParameterMap))
                        memberRemovals.Add(member.FullSpan);
                    else
                        keptMembers++;
                }

                if (keptMembers == 0)
                {
                    removals.Add(block.FullSpan);
                }
                else
                {
                    keptBlocks++;
                    removals.AddRange(memberRemovals);
                }
            }

            if (keptBlocks == 0)
            {
                _removals.Add(container.FullSpan);
                return;
            }

            _kept++;
            _removals.AddRange(removals);
        }

        private (
            INamedTypeSymbol? Receiver,
            IReadOnlyDictionary<string, string> TypeParameters
        ) ResolveReceiver(
            ExtensionBlockDeclarationSyntax block,
            string ns,
            IReadOnlyList<string> usings
        )
        {
            var map = new Dictionary<string, string>();
            var receiverSyntax = block.ParameterList.Parameters.FirstOrDefault()?.Type;

            while (receiverSyntax is NullableTypeSyntax nullable)
                receiverSyntax = nullable.ElementType;

            string? qualifier = null;
            string? name = null;
            var typeArguments = new List<TypeSyntax>();

            switch (receiverSyntax)
            {
                case PredefinedTypeSyntax predefined
                    when PredefinedTypes.TryGetValue(
                        predefined.Keyword.Text,
                        out var predefinedName
                    ):
                    qualifier = "System";
                    name = predefinedName;
                    break;

                case IdentifierNameSyntax identifier:
                    name = identifier.Identifier.Text;
                    break;

                case GenericNameSyntax generic:
                    name = generic.Identifier.Text;
                    typeArguments.AddRange(generic.TypeArgumentList.Arguments);
                    break;

                case QualifiedNameSyntax qualified:
                    qualifier = qualified.Left.ToString();
                    name = qualified.Right.Identifier.Text;
                    if (qualified.Right is GenericNameSyntax qualifiedGeneric)
                        typeArguments.AddRange(qualifiedGeneric.TypeArgumentList.Arguments);
                    break;
            }

            if (name is null)
                return (null, map);

            var blockTypeParameters = block
                .TypeParameterList?.Parameters.Select(p => p.Identifier.Text)
                .ToList();

            for (var i = 0; i < typeArguments.Count; i++)
            {
                if (
                    typeArguments[i] is IdentifierNameSyntax argument
                    && blockTypeParameters?.Contains(argument.Identifier.Text) == true
                )
                    map[argument.Identifier.Text] = "#" + i;
            }

            // Type parameters that don't map to the receiver's can't be matched
            foreach (var typeParameter in blockTypeParameters ?? [])
            {
                if (!map.ContainsKey(typeParameter))
                    map[typeParameter] = "#?" + typeParameter;
            }

            var candidates = new List<string>();
            if (qualifier is not null)
            {
                candidates.Add(qualifier);
            }
            else
            {
                for (var scope = ns; scope.Length > 0; )
                {
                    candidates.Add(scope);
                    var lastDot = scope.LastIndexOf('.');
                    scope = lastDot < 0 ? "" : scope.Substring(0, lastDot);
                }

                candidates.AddRange(usings);
                candidates.Add("");
            }

            foreach (var candidate in candidates)
            {
                var type = FindType(
                    candidate.Length == 0 ? name : candidate + "." + name,
                    typeArguments.Count
                );

                if (type is not null)
                    return (type, map);
            }

            return (null, map);
        }

        private INamedTypeSymbol? FindType(string fullName, int arity) =>
            compilation
                .GetTypesByMetadataName(arity == 0 ? fullName : fullName + "`" + arity)
                .FirstOrDefault(t => compilation.IsSymbolAccessibleWithin(t, compilation.Assembly));

        private bool MemberExists(
            INamedTypeSymbol type,
            MemberDeclarationSyntax member,
            IReadOnlyDictionary<string, string> typeParameterMap
        )
        {
            var isStatic = member.Modifiers.Any(m => m.IsKind(SyntaxKind.StaticKeyword));

            switch (member)
            {
                case MethodDeclarationSyntax method:
                {
                    var map = typeParameterMap.ToDictionary(p => p.Key, p => p.Value);

                    var methodTypeParameters = method.TypeParameterList?.Parameters ?? [];
                    for (var i = 0; i < methodTypeParameters.Count; i++)
                        map[methodTypeParameters[i].Identifier.Text] = "!!" + i;

                    var signature = SignatureCanonicalizer.Canonicalize(
                        method.ParameterList.Parameters,
                        map,
                        semanticModel
                    );

                    if (signature is null)
                        return false;

                    return GetHierarchy(type)
                        .SelectMany(t => t.GetMembers(method.Identifier.Text))
                        .OfType<IMethodSymbol>()
                        .Any(m =>
                            m.MethodKind == MethodKind.Ordinary
                            && m.IsStatic == isStatic
                            && m.Arity == methodTypeParameters.Count
                            && compilation.IsSymbolAccessibleWithin(m, compilation.Assembly)
                            && SignatureCanonicalizer.Canonicalize(m.Parameters) == signature
                        );
                }

                case PropertyDeclarationSyntax property:
                    return GetHierarchy(type)
                        .SelectMany(t => t.GetMembers(property.Identifier.Text))
                        .OfType<IPropertySymbol>()
                        .Any(p =>
                            !p.IsIndexer
                            && p.IsStatic == isStatic
                            && compilation.IsSymbolAccessibleWithin(p, compilation.Assembly)
                        );

                default:
                    return false;
            }
        }

        private static IEnumerable<INamedTypeSymbol> GetHierarchy(INamedTypeSymbol type)
        {
            for (var current = type; current is not null; current = current.BaseType)
                yield return current;
        }
    }
}
