// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Input.Actions;

internal static class InputSlots
{
    internal const int Count = Seats + 1;
    internal const int Everyone = Seats;
    internal const int Seats = SeatAssigner.Count;
}
