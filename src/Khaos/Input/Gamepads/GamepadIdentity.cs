// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Gamepads;

internal readonly record struct GamepadIdentity(ushort Vendor, ushort Product, string Name, string? Serial)
{
    internal bool IsSameGamepad(in GamepadIdentity other)
        => Serial is not null && IsSameModel(in other) && string.Equals(Serial, other.Serial, StringComparison.Ordinal);

    internal bool IsSameModel(in GamepadIdentity other)
        => Vendor == other.Vendor && Product == other.Product && (Vendor != 0 || string.Equals(Name, other.Name, StringComparison.Ordinal));
}
