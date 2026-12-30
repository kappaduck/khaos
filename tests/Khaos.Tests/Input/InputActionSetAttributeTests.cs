// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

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
}
