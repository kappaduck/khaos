// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Gamepads;

internal sealed class SeatAssigner
{
    internal const int Count = 4;
    internal const int None = -1;

    private readonly uint[] _devices = new uint[Count];
    private readonly GamepadIdentity?[] _lastSeated = new GamepadIdentity?[Count];

    internal bool Full => FirstFreeSeat() == None;

    internal int Assign(uint device, in GamepadIdentity identity)
    {
        if (SeatOf(device) != None)
            return None;

        int seat = SeatLeftBy(in identity);

        if (seat == None)
            seat = FirstUnusedSeat();

        if (seat == None)
            seat = FirstFreeSeat();

        if (seat == None)
            return None;

        _devices[seat] = device;
        _lastSeated[seat] = identity;

        return seat;
    }

    internal int SeatOf(uint device) => device == 0 ? None : Array.IndexOf(_devices, device);

    internal void Vacate(int seat) => _devices[seat] = 0;

    private int SeatLeftBy(in GamepadIdentity identity)
    {
        int sameModel = None;

        for (int seat = 0; seat < Count; seat++)
        {
            if (_devices[seat] != 0 || !TryGetLast(seat, out GamepadIdentity last))
                continue;

            if (identity.IsSameGamepad(in last))
                return seat;

            if (sameModel == None && identity.IsSameModel(in last))
                sameModel = seat;
        }

        return sameModel;
    }

    private bool TryGetLast(int seat, out GamepadIdentity last)
    {
        last = _lastSeated[seat].GetValueOrDefault();
        return _lastSeated[seat].HasValue;
    }

    private int FirstUnusedSeat() => Array.IndexOf(_lastSeated, null);

    private int FirstFreeSeat() => Array.IndexOf(_devices, 0u);
}
