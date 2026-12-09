using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace PolyShim.Generators;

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
    private static readonly ConditionalWeakTable<
        Compilation,
        IReadOnlyDictionary<string, IMethodSymbol[]>
    > ExtensionMethods = new();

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

    public static string? Prune(
        SyntaxTree tree,
        Compilation compilation,
        Compilation sourceCompilation
    )
    {
        var root = (CompilationUnitSyntax)tree.GetRoot();
        var walker = new Walker(compilation, sourceCompilation.GetSemanticModel(tree));
        walker.VisitMembers(
            root.Members,
            "",
            root.Usings.Select(Walker.GetUsedNamespace).OfType<string>().ToList()
        );

        return walker.Apply(tree);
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
                    {
                        var arity = @class.TypeParameterList?.Parameters.Count ?? 0;
                        var type = FindType(
                            ns.Length == 0
                                ? @class.Identifier.Text
                                : ns + "." + @class.Identifier.Text,
                            arity
                        );

                        if (type is not null)
                            PruneType(@class, ns);
                        else
                            PruneExtensionContainer(@class, ns, usings);

                        break;
                    }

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
                var receiverSyntax = block.ParameterList.Parameters.FirstOrDefault()?.Type;

                var keptMembers = 0;
                var memberRemovals = new List<TextSpan>();

                foreach (var member in block.Members)
                {
                    if (
                        receiver is not null
                        && MemberExists(
                            receiver,
                            member,
                            typeParameterMap,
                            receiverSyntax,
                            ns,
                            usings
                        )
                    )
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
            IReadOnlyDictionary<string, string> typeParameterMap,
            TypeSyntax? receiverSyntax = null,
            string? extensionNamespace = null,
            IReadOnlyList<string>? extensionUsings = null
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

                    var existsOnType = GetHierarchy(type)
                        .SelectMany(t => t.GetMembers(method.Identifier.Text))
                        .OfType<IMethodSymbol>()
                        .Any(m =>
                            m.MethodKind == MethodKind.Ordinary
                            && m.IsStatic == isStatic
                            && m.Arity == methodTypeParameters.Count
                            && compilation.IsSymbolAccessibleWithin(m, compilation.Assembly)
                            && SignatureCanonicalizer.Canonicalize(m.Parameters) == signature
                        );

                    return existsOnType
                        || (
                            !isStatic
                            && receiverSyntax is not null
                            && ExtensionMethodExists(
                                receiverSyntax,
                                method,
                                signature,
                                typeParameterMap,
                                extensionNamespace,
                                extensionUsings
                            )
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

        private bool ExtensionMethodExists(
            TypeSyntax receiverSyntax,
            MethodDeclarationSyntax method,
            string signature,
            IReadOnlyDictionary<string, string> typeParameterMap,
            string? extensionNamespace,
            IReadOnlyList<string>? extensionUsings
        )
        {
            var receiverType = semanticModel.GetTypeInfo(receiverSyntax).Type;
            if (receiverType is not INamedTypeSymbol namedReceiverType)
                return false;

            if (
                !ExtensionMethods
                    .GetValue(compilation, BuildExtensionMethodIndex)
                    .TryGetValue(method.Identifier.Text, out var candidates)
            )
                return false;

            return candidates.Any(candidate =>
            {
                if (
                    !candidate.IsExtensionMethod
                    || !candidate.IsStatic
                    || candidate.Parameters.Length == 0
                    || !compilation.IsSymbolAccessibleWithin(candidate, compilation.Assembly)
                )
                    return false;

                var candidateNamespace = candidate.ContainingNamespace.ToDisplayString();
                if (
                    candidateNamespace != extensionNamespace
                    && extensionUsings?.Contains(candidateNamespace) != true
                )
                    return false;

                var candidateReceiver = candidate.Parameters[0].Type;
                if (
                    candidateReceiver is not INamedTypeSymbol namedCandidateReceiver
                    || !SymbolEqualityComparer.Default.Equals(
                        namedCandidateReceiver.OriginalDefinition,
                        namedReceiverType.OriginalDefinition
                    )
                )
                    return false;

                var candidateTypeParameterMap = new Dictionary<string, string>();
                if (
                    !MapTypeParameters(
                        candidateReceiver,
                        receiverType,
                        typeParameterMap,
                        candidateTypeParameterMap
                    )
                )
                    return false;

                var methodTypeParameterCount = 0;
                foreach (var typeParameter in candidate.TypeParameters)
                {
                    if (!candidateTypeParameterMap.ContainsKey(typeParameter.Name))
                        candidateTypeParameterMap[typeParameter.Name] =
                            "!!" + methodTypeParameterCount++;
                }

                if (methodTypeParameterCount != (method.TypeParameterList?.Parameters.Count ?? 0))
                    return false;

                return SignatureCanonicalizer.Canonicalize(
                        candidate.Parameters.Skip(1),
                        candidateTypeParameterMap
                    ) == signature;
            });
        }

        private static IReadOnlyDictionary<string, IMethodSymbol[]> BuildExtensionMethodIndex(
            Compilation compilation
        )
        {
            var methods = new Dictionary<string, List<IMethodSymbol>>(StringComparer.Ordinal);

            void VisitType(INamedTypeSymbol type)
            {
                foreach (
                    var method in type.GetMembers()
                        .OfType<IMethodSymbol>()
                        .Where(m => m.IsExtensionMethod)
                )
                {
                    if (!methods.TryGetValue(method.Name, out var overloads))
                        methods.Add(method.Name, overloads = []);

                    overloads.Add(method);
                }

                foreach (var nestedType in type.GetTypeMembers())
                    VisitType(nestedType);
            }

            void VisitNamespace(INamespaceSymbol @namespace)
            {
                foreach (var member in @namespace.GetMembers())
                {
                    switch (member)
                    {
                        case INamespaceSymbol nestedNamespace:
                            VisitNamespace(nestedNamespace);
                            break;

                        case INamedTypeSymbol type:
                            VisitType(type);
                            break;
                    }
                }
            }

            VisitNamespace(compilation.Assembly.GlobalNamespace);
            foreach (var reference in compilation.References)
            {
                if (compilation.GetAssemblyOrModuleSymbol(reference) is IAssemblySymbol assembly)
                    VisitNamespace(assembly.GlobalNamespace);
            }

            return methods.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.ToArray(),
                StringComparer.Ordinal
            );
        }

        private static bool MapTypeParameters(
            ITypeSymbol candidateType,
            ITypeSymbol sourceType,
            IReadOnlyDictionary<string, string> sourceTypeParameterMap,
            IDictionary<string, string> candidateTypeParameterMap
        )
        {
            if (
                candidateType is ITypeParameterSymbol
                {
                    TypeParameterKind: TypeParameterKind.Method
                } typeParameter
            )
            {
                var canonicalSourceType = SignatureCanonicalizer.Canonicalize(
                    sourceType,
                    sourceTypeParameterMap
                );
                if (canonicalSourceType is null)
                    return false;

                candidateTypeParameterMap[typeParameter.Name] = canonicalSourceType;
                return true;
            }

            if (candidateType is IArrayTypeSymbol candidateArray)
            {
                return sourceType is IArrayTypeSymbol sourceArray
                    && candidateArray.Rank == sourceArray.Rank
                    && MapTypeParameters(
                        candidateArray.ElementType,
                        sourceArray.ElementType,
                        sourceTypeParameterMap,
                        candidateTypeParameterMap
                    );
            }

            if (candidateType is IPointerTypeSymbol candidatePointer)
            {
                return sourceType is IPointerTypeSymbol sourcePointer
                    && MapTypeParameters(
                        candidatePointer.PointedAtType,
                        sourcePointer.PointedAtType,
                        sourceTypeParameterMap,
                        candidateTypeParameterMap
                    );
            }

            if (candidateType is INamedTypeSymbol candidateNamedType)
            {
                if (
                    sourceType is not INamedTypeSymbol sourceNamedType
                    || !SymbolEqualityComparer.Default.Equals(
                        candidateNamedType.OriginalDefinition,
                        sourceNamedType.OriginalDefinition
                    )
                    || candidateNamedType.TypeArguments.Length
                        != sourceNamedType.TypeArguments.Length
                )
                    return false;

                for (var i = 0; i < candidateNamedType.TypeArguments.Length; i++)
                {
                    if (
                        !MapTypeParameters(
                            candidateNamedType.TypeArguments[i],
                            sourceNamedType.TypeArguments[i],
                            sourceTypeParameterMap,
                            candidateTypeParameterMap
                        )
                    )
                        return false;
                }

                return true;
            }

            return SignatureCanonicalizer.Canonicalize(candidateType)
                == SignatureCanonicalizer.Canonicalize(sourceType, sourceTypeParameterMap);
        }

        private static IEnumerable<INamedTypeSymbol> GetHierarchy(INamedTypeSymbol type)
        {
            for (var current = type; current is not null; current = current.BaseType)
                yield return current;
        }
    }
}
