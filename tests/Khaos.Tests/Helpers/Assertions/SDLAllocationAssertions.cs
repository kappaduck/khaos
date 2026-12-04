// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using TUnit.Assertions.Core;
using TUnit.Assertions.Should.Core;

namespace KappaDuck.Khaos.Tests.Helpers.Assertions;

internal static class SDLAllocationAssertions
{
    extension(IShouldSource<SDLAllocationScope> source)
    {
        internal ShouldAssertion<SDLAllocationScope> BeFreed() => Expect(source, true, ".BeFreed()");

        internal ShouldAssertion<SDLAllocationScope> NotBeFreed() => Expect(source, freed: false, ".NotBeFreed()");
    }

    private static ShouldAssertion<SDLAllocationScope> Expect(IShouldSource<SDLAllocationScope> source, bool freed, string call)
    {
        _ = source.Context.ExpressionBuilder.Append(call);
        FreedAssertion assertion = new(source.Context, freed);

        if (source.ConsumeBecauseMessage() is { } because)
            _ = assertion.Because(because);

        return new ShouldAssertion<SDLAllocationScope>(source.Context, assertion);
    }

    private sealed class FreedAssertion(AssertionContext<SDLAllocationScope> context, bool freed) : Assertion<SDLAllocationScope>(context)
    {
        protected override Task<AssertionResult> CheckAsync(EvaluationMetadata<SDLAllocationScope> metadata)
        {
            AssertionResult result = (metadata.Value?.Live, freed) switch
            {
                (null, _) => AssertionResult.Failed("the scope was null"),
                (0, true) or ( > 0, false) => AssertionResult.Passed,
                (0, false) => AssertionResult.Failed("every allocation was freed"),
                (1, true) => AssertionResult.Failed("1 allocation is still live"),
                (int live, _) => AssertionResult.Failed($"{live} allocations are still live"),
            };

            return Task.FromResult(result);
        }

        protected override string GetExpectation() => freed
            ? "to have freed every SDL allocation made in the scope"
            : "to still hold an SDL allocation made in the scope";
    }
}
