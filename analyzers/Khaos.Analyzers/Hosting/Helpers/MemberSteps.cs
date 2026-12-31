// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace KappaDuck.Khaos.Analyzers.Hosting.Helpers;

internal sealed class MemberSteps(IReadOnlyDictionary<ISymbol, int> members, Func<IMethodSymbol, FirstUse> enter)
{
    private readonly Dictionary<CaptureId, int> _captures = [];

    private List<MemberStep> _steps = [];

    internal List<MemberStep>[] Of(ControlFlowGraph graph)
    {
        foreach (IFlowCaptureOperation capture in graph.Blocks.SelectMany(static block => block.Operations).OfType<IFlowCaptureOperation>())
        {
            if (MemberOf(capture.Value) is { } member)
                _captures[capture.Id] = member;
        }

        return [.. graph.Blocks.Select(Of)];
    }

    private int? MemberOf(IOperation operation)
        => operation is IMemberReferenceOperation { Instance: IInstanceReferenceOperation } reference && members.TryGetValue(reference.Member, out int member) ? member : null;

    private List<MemberStep> Of(BasicBlock block)
    {
        _steps = [];

        foreach (IOperation operation in block.Operations)
            Visit(operation);

        if (block.BranchValue is { } value)
            Visit(value);

        return _steps;
    }

    private int? TargetOf(IOperation operation)
        => operation is IFlowCaptureReferenceOperation reference && _captures.TryGetValue(reference.Id, out int member) ? member : MemberOf(operation);

    private void Visit(IOperation operation)
    {
        switch (operation)
        {
            case ISimpleAssignmentOperation assignment when TargetOf(assignment.Target) is { } member:
                Visit(assignment.Value);
                _steps.Add(MemberStep.Give(member));
                break;

            case IDeconstructionAssignmentOperation parts:
                Visit(parts.Value);
                _steps.AddRange(parts.Target.DescendantsAndSelf().Select(TargetOf).OfType<int>().Select(MemberStep.Give));
                break;

            case IArgumentOperation { Parameter.RefKind: RefKind.Out } argument when TargetOf(argument.Value) is { } member:
                _steps.Add(MemberStep.Give(member));
                break;

            case IInvocationOperation { Instance: IInstanceReferenceOperation, IsVirtual: false } call:
                VisitAll(call);
                _steps.Add(MemberStep.Call(enter(call.TargetMethod)));
                break;

            case IFlowCaptureOperation capture when MemberOf(capture.Value) is not null:
            case IIsNullOperation:
            case INameOfOperation:
                break;

            case IOperation when TargetOf(operation) is { } member:
                _steps.Add(MemberStep.Read(member));
                break;

            default:
                VisitAll(operation);
                break;
        }
    }

    private void VisitAll(IOperation operation)
    {
        foreach (IOperation child in operation.ChildOperations)
            Visit(child);
    }
}
