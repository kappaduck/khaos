// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Collections;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// Goes through the cells of a <see cref="RectI"/>, row by row, for <c>foreach</c>.
/// </summary>
public ref struct CellEnumerator : IEnumerator<PointI>
{
    private readonly int _left;
    private readonly int _top;
    private readonly int _right;
    private readonly int _bottom;

    private int _x;
    private int _y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal CellEnumerator(RectI rect)
    {
        bool empty = rect.IsEmpty;

        _left = rect.Left;
        _top = rect.Top;
        _right = empty ? rect.Left : rect.Right;
        _bottom = empty ? rect.Top : rect.Bottom;

        _x = _left - 1;
        _y = _top;
    }

    /// <summary>
    /// The current cell.
    /// </summary>
    public readonly PointI Current => new(_x, _y);

    /// <inheritdoc/>
    readonly object IEnumerator.Current => Current;

    /// <inheritdoc/>
    public readonly void Dispose()
    {
    }

    /// <summary>
    /// Gives itself, for <c>foreach</c>.
    /// </summary>
    /// <returns>The same enumerator.</returns>
    public readonly CellEnumerator GetEnumerator() => this;

    /// <summary>
    /// Goes to the next cell.
    /// </summary>
    /// <returns><see langword="true"/> when there is one.</returns>
    public bool MoveNext()
    {
        if (++_x < _right)
            return true;

        if (++_y < _bottom)
        {
            _x = _left;
            return true;
        }

        _x = _right;
        return false;
    }

    /// <summary>
    /// Goes back before the first cell.
    /// </summary>
    public void Reset()
    {
        _x = _left - 1;
        _y = _top;
    }
}
