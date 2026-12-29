// Copyright (c) KappaDuck.
// Licensed under the MIT license.

internal static class RealGamepads
{
    [Before(TestSession)]
    public static void Hide()
    {
        GamepadModel kept = GamepadModel.Default;
        SDLEnvironment.Set(NativeNames.GameControllerIgnoreDevicesExcept, $"0x{kept.Vendor:X4}/0x{kept.Product:X4}");
    }
}
