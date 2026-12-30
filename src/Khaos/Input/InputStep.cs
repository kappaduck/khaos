// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A move of one cell on a grid, read from <see cref="InputStick.Step"/>. X and Y are -1, 0 or 1, and Y is positive downward.
/// </summary>
/// <param name="X">The move to the left, at -1, or to the right, at 1.</param>
/// <param name="Y">The move up, at -1, or down, at 1.</param>
public readonly record struct InputStep(int X, int Y)
{
    /// <summary>
    /// Turns a step into a displacement.
    /// </summary>
    /// <param name="step">The step.</param>
    public static implicit operator Vector2(InputStep step) => new(step.X, step.Y);

    /// <summary>
    /// Moves a cell by one step.
    /// </summary>
    /// <param name="cell">The cell to start from.</param>
    /// <param name="step">The step to make.</param>
    /// <returns>The cell after the step.</returns>
    public static PointI operator +(PointI cell, InputStep step) => new(cell.X + step.X, cell.Y + step.Y);
}
