// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall;

internal static class Palette
{
    private static readonly Color[] _rows =
    [
        Color.FromHex("#F2545B"), Color.FromHex("#F6824A"), Color.FromHex("#F9B24E"), Color.FromHex("#F2DC66"),
        Color.FromHex("#8FD175"), Color.FromHex("#45B8AC"), Color.FromHex("#4A8FE0"), Color.FromHex("#7E6BD6")
    ];

    public static ReadOnlySpan<Color> Rows => _rows;
}
