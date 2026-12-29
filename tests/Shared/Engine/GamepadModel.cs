// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Testing.Engine;

internal sealed record GamepadModel(ushort Vendor, ushort Product, string Name)
{
    private const ushort TestVendor = 0x4B48;

    internal static GamepadModel ByCable => Default with { Name = "Khaos Test Gamepad by cable" };

    internal static GamepadModel Default => new(TestVendor, 1, "Khaos Test Gamepad");

    internal static GamepadModel DualSense => new(0x054C, 0x0CE6, "DualSense Wireless Controller");

    internal static GamepadModel Other => Default with { Product = 2 };

    internal static GamepadModel Plain => Default with { HasLight = false, HasMotors = false };

    internal bool HasLight { get; init; } = true;

    internal bool HasMotors { get; init; } = true;
}
