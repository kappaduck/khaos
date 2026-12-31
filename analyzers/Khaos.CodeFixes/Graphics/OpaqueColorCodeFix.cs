// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Graphics;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(OpaqueColorCodeFix))]
public sealed class OpaqueColorCodeFix : CodeFixProvider
{
    private const string ColorWithoutAlpha = "KHAOS501";
    private const string Title = "Make the color opaque";
    private const string WrittenProperty = "Written";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [ColorWithoutAlpha];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (context.Diagnostics[0].Properties.TryGetValue(WrittenProperty, out string? written) && written is not null)
            context.RegisterCodeFix(CodeAction.Create(Title, cancellationToken => WriteAsync(context.Document, context.Span, written, cancellationToken), Title), context.Diagnostics);

        return Task.CompletedTask;
    }

    private static async Task<Document> WriteAsync(Document document, TextSpan span, string written, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.Replace(span, written));
    }
}
