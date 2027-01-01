// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// One step on a grid, from <see cref="InputStick.Step"/>.
/// </summary>
/// <param name="X">-1 to the left, 1 to the right, or 0.</param>
/// <param name="Y">-1 up, 1 down, or 0.</param>
public readonly record struct InputStep(int X, int Y)
{
    /// <summary>
    /// Turns a step into a vector.
    /// </summary>
    /// <param name="step">The step.</param>
    public static implicit operator Vector2(InputStep step) => new(step.X, step.Y);

    /// <summary>
    /// Moves a cell of the grid by one step.
    /// </summary>
    /// <param name="cell">The cell to start from.</param>
    /// <param name="step">The step to take.</param>
    /// <returns>The cell after the step.</returns>
    public static PointI operator +(PointI cell, InputStep step) => new(cell.X + step.X, cell.Y + step.Y);
}
