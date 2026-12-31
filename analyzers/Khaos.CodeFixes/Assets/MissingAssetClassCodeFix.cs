// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MissingAssetClassCodeFix))]
[Shared]
public sealed class MissingAssetClassCodeFix : CodeFixProvider
{
    private const string AssetWithoutFile = "KHAOS402";
    private const string AttributeType = "AssetFolderAttribute";
    private const string AttributesNamespace = "KappaDuck.Khaos.Assets";
    private const string FileName = $"{AssetPaths.GameName}.cs";
    private const string MissingClassProperty = "MissingClass";
    private const string Title = $"Add the class '{AssetPaths.GameName}' that names the files of '{AssetPaths.Root}'";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetWithoutFile];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!context.Diagnostics[0].Properties.ContainsKey(MissingClassProperty))
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root is not CompilationUnitSyntax unit || model is null)
            return;

        int position = context.Span.Start;

        if (model.LookupNamespacesAndTypes(position, name: AssetPaths.GameName).Any(static symbol => symbol is INamedTypeSymbol))
            return;

        bool isInOneFile = IsGameInOneFile(unit);

        if (!isInOneFile && context.Document.Project.Documents.Any(document => string.Equals(document.Name, FileName, StringComparison.OrdinalIgnoreCase) && document.Folders.SequenceEqual(context.Document.Folders)))
            return;

        bool isInReach = model.LookupNamespacesAndTypes(position, name: AttributeType).Length > 0;

        Func<CancellationToken, Task<Solution>> add = isInOneFile
            ? cancellationToken => AppendAsync(context.Document, isInReach, cancellationToken)
            : cancellationToken => AddFileAsync(context.Document, model.GetEnclosingSymbol(position, cancellationToken)?.ContainingNamespace, isInReach && !HasOwnUsing(unit), cancellationToken);

        context.RegisterCodeFix(CodeAction.Create(Title, add, Title), context.Diagnostics);

        static bool IsGameInOneFile(CompilationUnitSyntax unit) => unit.Members.Any(static member => member is GlobalStatementSyntax);
    }

    private static bool HasOwnUsing(CompilationUnitSyntax unit)
    {
        return unit.DescendantNodes(static node => node is CompilationUnitSyntax or BaseNamespaceDeclarationSyntax)
            .OfType<UsingDirectiveSyntax>()
            .Any(static directive => directive.GlobalKeyword.ValueText.Length == 0 && string.Equals(directive.Name?.ToString(), AttributesNamespace, StringComparison.Ordinal));
    }

    private static async Task<Solution> AddFileAsync(Document game, INamespaceSymbol? @namespace, bool isInReach, CancellationToken cancellationToken)
    {
        SourceText text = await game.GetTextAsync(cancellationToken).ConfigureAwait(false);
        string line = LineEndingOf(text);

        string directive = isInReach ? string.Empty : $"using {AttributesNamespace};{line}{line}";
        string declaration = @namespace is { IsGlobalNamespace: false } ? $"namespace {@namespace.ToDisplayString()};{line}{line}" : string.Empty;

        return game.Project.AddDocument(FileName, SourceText.From(directive + declaration + ClassWith(string.Empty, line), text.Encoding), game.Folders).Project.Solution;
    }

    private static async Task<Solution> AppendAsync(Document game, bool isInReach, CancellationToken cancellationToken)
    {
        SourceText text = await game.GetTextAsync(cancellationToken).ConfigureAwait(false);
        string line = LineEndingOf(text);

        int end = text.ToString().TrimEnd().Length;
        string added = line + line + ClassWith(isInReach ? string.Empty : $"{AttributesNamespace}.", line);

        return game.WithText(text.Replace(TextSpan.FromBounds(end, text.Length), added)).Project.Solution;
    }

    private static string ClassWith(string qualifier, string line)
        => $"[{qualifier}AssetFolder(\"{AssetPaths.Root}\")]{line}internal static partial class {AssetPaths.GameName};{line}";

    private static string LineEndingOf(SourceText text)
    {
        TextLine first = text.Lines[0];
        string ending = text.ToString(TextSpan.FromBounds(first.End, first.EndIncludingLineBreak));

        return ending.Length > 0 ? ending : "\n";
    }
}
