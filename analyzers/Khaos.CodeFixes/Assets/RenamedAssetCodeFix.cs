// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.CodeFixes.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RenamedAssetCodeFix))]
public sealed class RenamedAssetCodeFix : CodeFixProvider
{
    private const string AssetWithoutFile = "KHAOS402";
    private const int MaxProposals = 3;

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetWithoutFile];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        MemberAccessExpressionSyntax? access = root?.FindNode(context.Span).FirstAncestorOrSelf<MemberAccessExpressionSyntax>();

        if (access is null || model is null)
            return;

        if (!AssetNames.TryFindFolder(access, model, context.CancellationToken, out INamedTypeSymbol? folder))
            return;

        string missing = access.Name.Identifier.ValueText;
        HashSet<string> names = new(folder.GetMembers().OfType<IPropertySymbol>().Select(static property => property.Name), StringComparer.Ordinal);
        HashSet<string> used = await UsedNamesAsync(context.Document.Project, folder, names, context.CancellationToken).ConfigureAwait(false);

        IEnumerable<string> proposals = names
            .Select(name => (Name: name, Used: used.Contains(name), Distance: DistanceBetween(missing, name)))
            .Where(candidate => !candidate.Used || candidate.Distance <= Math.Max(1, missing.Length / 3))
            .OrderBy(static candidate => candidate.Used)
            .ThenBy(static candidate => candidate.Distance)
            .ThenBy(static candidate => candidate.Name, StringComparer.Ordinal)
            .Take(MaxProposals)
            .Select(static candidate => candidate.Name);

        foreach (string proposal in proposals)
        {
            string title = $"Use '{proposal}' in place of '{missing}'";
            context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => ReplaceAsync(context.Document.Project, folder, missing, proposal, cancellationToken), title), context.Diagnostics);
        }
    }

    private static async Task<HashSet<string>> UsedNamesAsync(Project project, INamedTypeSymbol folder, HashSet<string> names, CancellationToken cancellationToken)
    {
        HashSet<string> used = [with(StringComparer.Ordinal)];

        foreach (Document document in project.Documents)
            used.UnionWith((await AssetNames.UsesOfAsync(document, folder, names.Contains, cancellationToken).ConfigureAwait(false)).Select(static access => access.Name.Identifier.ValueText));

        return used;
    }

    private static async Task<Solution> ReplaceAsync(Project project, INamedTypeSymbol folder, string missing, string name, CancellationToken cancellationToken)
    {
        Solution solution = project.Solution;

        foreach (Document document in project.Documents)
        {
            MemberAccessExpressionSyntax[] uses = await AssetNames.UsesOfAsync(document, folder, used => string.Equals(used, missing, StringComparison.Ordinal), cancellationToken).ConfigureAwait(false);

            if (uses.Length > 0 && await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is { } root)
                solution = solution.WithDocumentSyntaxRoot(document.Id, root.ReplaceNodes(uses.Select(static access => access.Name), (old, _) => SyntaxFactory.IdentifierName(name).WithTriviaFrom(old)));
        }

        return solution;
    }

    private static int DistanceBetween(string left, string right)
    {
        int[] previous = [.. Enumerable.Range(0, right.Length + 1)];

        for (int i = 1; i <= left.Length; i++)
        {
            int[] current = new int[right.Length + 1];
            current[0] = i;

            for (int j = 1; j <= right.Length; j++)
            {
                int replaced = previous[j - 1] + (char.ToUpperInvariant(left[i - 1]) == char.ToUpperInvariant(right[j - 1]) ? 0 : 1);
                current[j] = Math.Min(replaced, Math.Min(previous[j], current[j - 1]) + 1);
            }

            previous = current;
        }

        return previous[right.Length];
    }
}
