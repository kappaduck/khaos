// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Input.Actions;

internal sealed class PushedSticks(int seats)
{
    private const int LeftSticks = 0b01010101;
    private const int SticksOfSeat = 2;

    private readonly int[] _x = new int[seats * SticksOfSeat];
    private readonly int[] _y = new int[seats * SticksOfSeat];

    private int _pushed;

    internal bool Move(int seat, GamepadStick stick, Vector2 value)
    {
        int place = (seat * SticksOfSeat) + (int)stick;

        int x = PushDirection.ZoneOf(value.X);
        int y = PushDirection.ZoneOf(value.Y);

        bool turned = CanTurn(_x[place], x) || CanTurn(_y[place], y);

        _x[place] = x;
        _y[place] = y;
        _pushed = (x | y) != 0 ? _pushed | (1 << place) : _pushed & ~(1 << place);

        return turned || IsAnotherPushed(place, stick);
    }

    private bool IsAnotherPushed(int place, GamepadStick stick) => (_pushed & (LeftSticks << (int)stick) & ~(1 << place)) != 0;

    private static bool CanTurn(int before, int zone) => zone != before && (int.IsEvenInteger(zone) || before * zone < 0);
}
