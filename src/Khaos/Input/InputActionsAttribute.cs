// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Marks the enum that lists the input actions of the game, one value per action, such as <c>Jump</c> or <c>Move</c>.
/// </summary>
/// <remarks>
/// Give each value its kind and its default bindings with <see cref="ButtonAttribute"/>, <see cref="AxisAttribute"/>
/// or <see cref="StickAttribute"/>. A game has one such enum.
/// </remarks>
[AttributeUsage(AttributeTargets.Enum, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class InputActionsAttribute : Attribute;
