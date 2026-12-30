// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

[assembly: TestInputActions]

namespace KappaDuck.Khaos.Tests.Fixtures;

[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
internal sealed class TestInputActionsAttribute : InputActionSetAttribute
{
    public override InputActionDefinition[] CreateActions() => [InputActionDefinition.Button("Jump", Scancode.Space, GamepadButton.South)];
}
