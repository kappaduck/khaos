// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Marks the enum of the actions of your game, such as <c>Jump</c> and <c>Move</c>. A game has one.
/// </summary>
/// <remarks>
/// Give each value a <see cref="ButtonAttribute"/>, an <see cref="AxisAttribute"/> or a <see cref="StickAttribute"/>,
/// with the keys that it starts with.
/// </remarks>
[AttributeUsage(AttributeTargets.Enum, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class InputActionsAttribute : Attribute;
