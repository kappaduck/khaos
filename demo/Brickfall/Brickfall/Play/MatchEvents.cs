// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Play;

internal readonly record struct BallLost(Point Place, Color Glow);

internal readonly record struct BrickBroken(Rect Bounds, Color Color, int Combo);

internal readonly record struct BrickCollapsed(Rect Bounds, Color Color);

internal readonly record struct MatchLost;

internal readonly record struct WallBuilt;

internal readonly record struct WallCleared(Point Ball);

internal readonly record struct WallFell;

[CustomEvents(typeof(BallLost), typeof(BrickBroken), typeof(BrickCollapsed), typeof(MatchLost), typeof(WallBuilt), typeof(WallCleared), typeof(WallFell))]
internal readonly partial struct MatchEvents;
