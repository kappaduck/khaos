// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using KappaDuck.Khaos.CodeFixes.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;
using System.Text;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(PlaceholderImageCodeFix))]
public sealed class PlaceholderImageCodeFix : CodeFixProvider
{
    private const string AssetFolder = "AssetFolder";
    private const string AssetWithoutFile = "KHAOS402";
    private const string FolderProperty = "Folder";
    private const string PlaceholderImage = "PlaceholderImage";
    private const int Size = 64;

    private static readonly string[] _assetMembers = [nameof(Equals), nameof(GetHashCode), nameof(GetType), "Path", nameof(ToString)];

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetWithoutFile];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!context.Diagnostics[0].Properties.TryGetValue(FolderProperty, out string? folder) || folder is null)
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<MemberAccessExpressionSyntax>() is not { } access || model is null)
            return;

        if (AssetNames.FolderOf(access, model, context.CancellationToken) is not { } folderType)
            return;

        INamedTypeSymbol type = folderType.ContainingType ?? folderType;

        if (AttributeOf(type, context.CancellationToken) is not { } attribute)
            return;

        if (context.Document.Project.Solution.GetDocument(attribute.SyntaxTree) is not { } document)
            return;

        (string Name, string File)[] missing = [.. MissingNames(access).Select(static name => (name, FileNameOf(name)))];

        if (!Array.TrueForAll(missing, static part => string.Equals(AssetPaths.NameOf(part.File), part.Name, StringComparison.Ordinal)))
            return;

        string path = $"{folder}/{string.Join("/", missing.Select(static part => part.File))}.png";
        string title = $"Add [PlaceholderImage(\"{path}\", {Size}, {Size})] to '{type.Name}'";

        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => AddAsync(document, attribute, path, cancellationToken), title), context.Diagnostics);
    }

    private static AttributeSyntax? AttributeOf(INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        return type.GetAttributes()
            .Where(static attribute => string.Equals(attribute.AttributeClass?.Name, $"{AssetFolder}Attribute", StringComparison.Ordinal))
            .Select(attribute => attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) as AttributeSyntax)
            .FirstOrDefault();
    }

    private static List<string> MissingNames(MemberAccessExpressionSyntax access)
    {
        List<string> names = [access.Name.Identifier.ValueText];

        for (SyntaxNode? node = access.Parent; node is MemberAccessExpressionSyntax next && !IsAssetMember(next); node = node.Parent)
            names.Add(next.Name.Identifier.ValueText);

        return names;

        static bool IsAssetMember(MemberAccessExpressionSyntax access) => _assetMembers.Contains(access.Name.Identifier.ValueText, StringComparer.Ordinal);
    }

    private static string FileNameOf(string name)
    {
        string written = name.TrimStart('_');
        StringBuilder file = new(written.Length + 4);

        for (int i = 0; i < written.Length; i++)
        {
            bool starts = i > 0 && char.IsUpper(written[i]);

            if (starts && char.IsUpper(written[i - 1]))
                return written;

            if (starts)
                file.Append('-');

            file.Append(char.ToLowerInvariant(written[i]));
        }

        return file.ToString();
    }

    private static async Task<Document> AddAsync(Document document, AttributeSyntax folder, string path, CancellationToken cancellationToken)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root?.FindNode(folder.Span).FirstAncestorOrSelf<AttributeListSyntax>() is not { Parent: ClassDeclarationSyntax declaration } list)
            return document;

        NameSyntax name = folder.Name is QualifiedNameSyntax qualified
            ? qualified.WithRight(SyntaxFactory.IdentifierName(PlaceholderImage))
            : SyntaxFactory.IdentifierName(PlaceholderImage);

        AttributeArgumentListSyntax arguments = SyntaxFactory.ParseAttributeArgumentList($"({SymbolDisplay.FormatLiteral(path, true)}, {Size}, {Size})")!;
        SyntaxTriviaList leading = list.GetLeadingTrivia();
        SyntaxTriviaList indentation = leading.Count > 0 && leading[^1].IsKind(SyntaxKind.WhitespaceTrivia) ? SyntaxFactory.TriviaList(leading[^1]) : SyntaxFactory.TriviaList();

        AttributeListSyntax added = SyntaxFactory.AttributeList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Attribute(name.WithoutTrivia(), arguments)))
            .WithLeadingTrivia(indentation)
            .WithTrailingTrivia(list.GetTrailingTrivia().Where(static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia) || trivia.IsKind(SyntaxKind.WhitespaceTrivia)).Reverse().Take(1));

        SyntaxList<AttributeListSyntax> lists = declaration.AttributeLists;
        int last = lists.LastIndexOf(static existing => existing.Attributes.Any(static attribute => attribute.Name.ToString().EndsWith(PlaceholderImage, StringComparison.Ordinal)));

        return document.WithSyntaxRoot(root.ReplaceNode(declaration, declaration.WithAttributeLists(lists.Insert(Math.Max(last, lists.IndexOf(list)) + 1, added))));
    }
}
