// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace KappaDuck.Khaos.Analyzers.Hosting.Helpers;

internal sealed class StartFlow(IReadOnlyDictionary<ISymbol, int> members, Func<SyntaxTree, SemanticModel> modelOf, CancellationToken cancellationToken)
{
    private readonly Dictionary<IMethodSymbol, FirstUse> _uses = [with(SymbolEqualityComparer.Default)];

    internal FirstUse In(IMethodSymbol method)
    {
        if (_uses.TryGetValue(method, out FirstUse? known))
            return known;

        cancellationToken.ThrowIfCancellationRequested();

        FirstUse none = FirstUse.None(members.Count);
        _uses[method] = none;

        return _uses[method] = GraphOf(method) is { } graph ? Follow(graph) : none;
    }

    private static MemberSet Before(BasicBlock block, ControlFlowGraph graph, MemberSet[] after, int count)
    {
        if (!block.Predecessors.IsEmpty)
        {
            MemberSet before = MemberSet.Full(count);

            foreach (ControlFlowBranch branch in block.Predecessors)
                before.IntersectWith(Through(branch, after));

            return before;
        }

        return HandlerOf(block)?.EnclosingRegion is { } guarded ? Before(graph.Blocks[guarded.FirstBlockOrdinal], graph, after, count) : new MemberSet(count);
    }

    private static ControlFlowRegion? HandlerOf(BasicBlock block)
    {
        ControlFlowRegion? region = block.EnclosingRegion;

        while (region is { Kind: not (ControlFlowRegionKind.Catch or ControlFlowRegionKind.Filter or ControlFlowRegionKind.FilterAndHandler or ControlFlowRegionKind.Finally) })
            region = region.EnclosingRegion;

        return region;
    }

    private static MemberSet Through(ControlFlowBranch branch, MemberSet[] after)
    {
        MemberSet given = after[branch.Source.Ordinal];

        if (branch.FinallyRegions.IsEmpty)
            return given;

        given = given.Copy();

        foreach (ControlFlowRegion region in branch.FinallyRegions)
            given.UnionWith(after[region.LastBlockOrdinal]);

        return given;
    }

    private FirstUse Follow(ControlFlowGraph graph)
    {
        List<MemberStep>[] steps = new MemberSteps(members, In).Of(graph);
        MemberSet[] given = [.. steps.Select(GivenBy)];
        MemberSet[] after = [.. graph.Blocks.Select(_ => MemberSet.Full(members.Count))];
        bool changed = true;

        while (changed)
        {
            changed = false;

            foreach (BasicBlock block in graph.Blocks.Where(static block => block.IsReachable))
            {
                MemberSet next = Before(block, graph, after, members.Count);
                next.UnionWith(given[block.Ordinal]);

                changed |= !next.IsSameAs(after[block.Ordinal]);
                after[block.Ordinal] = next;
            }
        }

        MemberSet readBefore = new(members.Count);

        foreach (BasicBlock block in graph.Blocks.Where(block => block.IsReachable && steps[block.Ordinal].Count > 0))
            Read(steps[block.Ordinal], Before(block, graph, after, members.Count), readBefore);

        return new FirstUse(after[^1], readBefore);
    }

    private static void Read(List<MemberStep> steps, MemberSet known, MemberSet readBefore)
    {
        foreach (MemberStep step in steps)
        {
            if (step.Called is { } called)
            {
                readBefore.UnionWithout(called.ReadBefore, known);
                known.UnionWith(called.Given);
            }
            else if (step.Gives)
            {
                known.Add(step.Member);
            }
            else if (!known.Contains(step.Member))
            {
                readBefore.Add(step.Member);
            }
        }
    }

    private MemberSet GivenBy(List<MemberStep> steps)
    {
        MemberSet given = new(members.Count);

        foreach (MemberStep step in steps)
        {
            if (step.Called is { } called)
            {
                given.UnionWith(called.Given);
            }
            else if (step.Gives)
            {
                given.Add(step.Member);
            }
        }

        return given;
    }

    private ControlFlowGraph? GraphOf(IMethodSymbol method)
    {
        if (method.IsAsync || method.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) is not MethodDeclarationSyntax syntax)
            return null;

        return modelOf(syntax.SyntaxTree).GetOperation(syntax, cancellationToken) is IMethodBodyOperation body ? ControlFlowGraph.Create(body, cancellationToken) : null;
    }
}
