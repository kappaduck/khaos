// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.CodeFixes.Hosting;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(OverrideCodeFix))]
public sealed class OverrideCodeFix : CodeFixProvider
{
    private const string LostOverride = "KHAOS103";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [LostOverride];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<MethodDeclarationSyntax>() is not { ParameterList.Parameters.Count: 0 } method || model is null)
            return;

        if (model.GetDeclaredSymbol(method, context.CancellationToken) is not { ReturnsVoid: true } symbol || !TryFindReal(symbol, out IMethodSymbol? real))
            return;

        string title = $"Override the '{real.Name}' of the game";
        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => OverrideAsync(context.Document, method, real, model, cancellationToken), title), context.Diagnostics);
    }

    private static bool IsNamedLike(IMethodSymbol method, IMethodSymbol lookalike) => string.Equals(method.Name, lookalike.Name, StringComparison.OrdinalIgnoreCase);

    private static async Task<Document> OverrideAsync(Document document, MethodDeclarationSyntax method, IMethodSymbol real, SemanticModel model, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        string kept = method.Modifiers.Any(SyntaxKind.AsyncKeyword) ? "async " : string.Empty;
        string parameters = string.Join(", ", real.Parameters.Select(parameter => $"{parameter.Type.ToMinimalDisplayString(model, method.SpanStart)} {parameter.Name}"));

        int start = method.Modifiers.Count > 0 ? method.Modifiers[0].SpanStart : method.ReturnType.SpanStart;

        return document.WithText(text.Replace(TextSpan.FromBounds(start, method.ParameterList.Span.End), $"protected override {kept}void {real.Name}({parameters})"));
    }

    private static bool TryFindReal(IMethodSymbol lookalike, [NotNullWhen(true)] out IMethodSymbol? real)
    {
        real = null;

        for (INamedTypeSymbol? type = lookalike.ContainingType; type is not null && real is null; type = type.BaseType)
        {
            real = type.GetMembers()
                .OfType<IMethodSymbol>()
                .FirstOrDefault(method => IsNamedLike(method, lookalike) && (method.IsOverride || method.IsVirtual || method.IsAbstract));
        }

        return real is { IsOverride: false };
    }
}
