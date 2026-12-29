// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL.Marshalling;

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    internal const string GamepadCapRgbLed = "SDL.joystick.cap.rgb_led";
    internal const string GamepadCapRumble = "SDL.joystick.cap.rumble";
    internal const string GamepadCapTriggerRumble = "SDL.joystick.cap.trigger_rumble";

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_AddGamepadMappingsFromFile", StringMarshalling = StringMarshalling.Utf8)]
    internal static safe partial int AddGamepadMappingsFromFile(string file);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// Nothing uses <paramref name="gamepad"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_CloseGamepad")]
    internal static unsafe partial void CloseGamepad(SDL_Gamepad* gamepad);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepadButtonLabel")]
    internal static unsafe partial int GetGamepadButtonLabel(SDL_Gamepad* gamepad, int button);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepadName")]
    [return: MarshalUsing(typeof(BorrowedUtf8StringMarshaller))]
    internal static unsafe partial string? GetGamepadName(SDL_Gamepad* gamepad);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepadProduct")]
    internal static unsafe partial ushort GetGamepadProduct(SDL_Gamepad* gamepad);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepadProperties")]
    internal static unsafe partial uint GetGamepadProperties(SDL_Gamepad* gamepad);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepads")]
    [return: MarshalUsing(typeof(OwnedBufferMarshaller<,>), CountElementName = nameof(count))]
    internal static safe partial OwnedBuffer<uint> GetGamepads(out int count);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepadSerial")]
    [return: MarshalUsing(typeof(BorrowedUtf8StringMarshaller))]
    internal static unsafe partial string? GetGamepadSerial(SDL_Gamepad* gamepad);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetGamepadVendor")]
    internal static unsafe partial ushort GetGamepadVendor(SDL_Gamepad* gamepad);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_OpenGamepad")]
    internal static safe partial SDL_Gamepad* OpenGamepad(uint instanceId);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RumbleGamepad")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool RumbleGamepad(SDL_Gamepad* gamepad, ushort lowFrequencyRumble, ushort highFrequencyRumble, uint durationMs);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RumbleGamepadTriggers")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool RumbleGamepadTriggers(SDL_Gamepad* gamepad, ushort leftRumble, ushort rightRumble, uint durationMs);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetGamepadLED")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetGamepadLED(SDL_Gamepad* gamepad, byte red, byte green, byte blue);

    /// <safety>
    /// <paramref name="gamepad"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetGamepadPlayerIndex")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetGamepadPlayerIndex(SDL_Gamepad* gamepad, int playerIndex);
}
