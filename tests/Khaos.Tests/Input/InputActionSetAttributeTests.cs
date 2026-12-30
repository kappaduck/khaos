// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using System.Reflection;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputActionSetAttributeTests
{
    [Test]
    public async Task FindShouldReadTheActionsOfTheAssembly()
    {
        InputActionDefinition[] actions = InputActionSetAttribute.Find(typeof(InputActionSetAttributeTests).Assembly);

        await actions.Single().Name.Should().BeEqualTo("Jump");
    }

    [Test]
    public async Task FindShouldGiveNoActionsForAnAssemblyWithoutThem()
    {
        InputActionDefinition[] actions = InputActionSetAttribute.Find(typeof(Game2D).Assembly);

        await actions.Length.Should().BeZero();
    }

    [Test]
    public async Task FindShouldRefuseTwoSetsOfActions()
    {
        AssemblyWithTwoSets assembly = new();

        await Assert.That(() => InputActionSetAttribute.Find(assembly))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("two sets of input actions");
    }

    private sealed class AssemblyWithTwoSets : Assembly
    {
        public override object[] GetCustomAttributes(Type attributeType, bool inherit)
            => new TestInputActionsAttribute[] { new(), new() };
    }
}
