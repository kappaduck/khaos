// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;
using System.Globalization;

namespace KappaDuck.Khaos.CodeFixes.Graphics;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(UsingPushCodeFix))]
[Shared]
public sealed class UsingPushCodeFix : CodeFixProvider
{
    private const string PushWithoutUsing = "KHAOS504";
    private const string ScopeName = "scope";
    private const string Title = "Keep the push until the end of the block, with a using";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [PushWithoutUsing];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<ExpressionStatementSyntax>() is { Parent: BlockSyntax } statement)
            context.RegisterCodeFix(CodeAction.Create(Title, cancellationToken => KeepAsync(context.Document, statement, cancellationToken), Title), context.Diagnostics);
    }

    private static async Task<Document> KeepAsync(Document document, ExpressionStatementSyntax statement, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        SemanticModel? model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        ITypeSymbol? type = model?.GetTypeInfo(statement.Expression, cancellationToken).Type;

        if (model is null || type is null)
            return document;

        string written = $"using {type.ToMinimalDisplayString(model, statement.SpanStart)} {FreeName(model, statement)} = ";

        return document.WithText(text.Replace(new TextSpan(statement.SpanStart, 0), written));
    }

    private static string FreeName(SemanticModel model, ExpressionStatementSyntax statement)
    {
        HashSet<string> taken = new(model.LookupSymbols(statement.SpanStart).Select(static symbol => symbol.Name), StringComparer.Ordinal);
        taken.UnionWith(statement.Parent!.DescendantNodes().OfType<VariableDeclaratorSyntax>().Select(static variable => variable.Identifier.ValueText));

        string name = ScopeName;

        for (int i = 2; taken.Contains(name); i++)
            name = ScopeName + i.ToString(CultureInfo.InvariantCulture);

        return name;
    }
}
