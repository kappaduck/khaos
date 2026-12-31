// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.CodeFixes.Assets.Helpers;

internal static class AssetAttributes
{
    private const string AssetFolderName = "AssetFolderAttribute";

    internal static async Task<Document> AddAsync(Document document, AttributeSyntax folder, string attribute, string arguments, CancellationToken cancellationToken)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root?.FindNode(folder.Span).FirstAncestorOrSelf<AttributeListSyntax>() is not { Parent: ClassDeclarationSyntax declaration } list)
            return document;

        NameSyntax name = folder.Name is QualifiedNameSyntax qualified
            ? qualified.WithRight(SyntaxFactory.IdentifierName(attribute))
            : SyntaxFactory.IdentifierName(attribute);

        SyntaxTriviaList leading = list.GetLeadingTrivia();
        SyntaxTriviaList indentation = leading.Count > 0 && leading[^1].IsKind(SyntaxKind.WhitespaceTrivia) ? SyntaxFactory.TriviaList(leading[^1]) : SyntaxFactory.TriviaList();

        AttributeListSyntax added = SyntaxFactory.AttributeList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Attribute(name.WithoutTrivia(), SyntaxFactory.ParseAttributeArgumentList(arguments))))
            .WithLeadingTrivia(indentation)
            .WithTrailingTrivia(list.GetTrailingTrivia().Where(static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia) || trivia.IsKind(SyntaxKind.WhitespaceTrivia)).Reverse().Take(1));

        SyntaxList<AttributeListSyntax> lists = declaration.AttributeLists;
        int last = lists.LastIndexOf(existing => existing.Attributes.Any(other => other.Name.ToString().EndsWith(attribute, StringComparison.Ordinal)));

        return document.WithSyntaxRoot(root.ReplaceNode(declaration, declaration.WithAttributeLists(lists.Insert(Math.Max(last, lists.IndexOf(list)) + 1, added))));
    }

    internal static bool TryFindFolder(INamedTypeSymbol type, CancellationToken cancellationToken, [NotNullWhen(true)] out AttributeSyntax? folder)
    {
        folder = type.GetAttributes()
            .Where(static attribute => string.Equals(attribute.AttributeClass?.Name, AssetFolderName, StringComparison.Ordinal))
            .Select(attribute => attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) as AttributeSyntax)
            .FirstOrDefault();

        return folder is not null;
    }
}
