// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Tests.Helpers;

internal sealed record CodeFixResult(Project Project, ImmutableArray<CodeAction> Actions)
{
    internal string Titles => string.Join(Environment.NewLine, Actions.Select(static action => action.Title));

    internal async Task<string> ApplyAsync(string source)
    {
        ImmutableArray<CodeActionOperation> operations = await Actions[0].GetOperationsAsync(CancellationToken.None);
        Solution changed = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution;

        Document document = changed.GetProject(Project.Id)!.Documents.Single(document => string.Equals(document.Name, source, StringComparison.Ordinal));
        return (await document.GetTextAsync()).ToString();
    }
}
