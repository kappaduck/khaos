// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace KappaDuck.Khaos.Testing.Engine;

internal sealed partial class VirtualGamepad : IDisposable
{
    private const ushort AxisCount = 6;
    private const ushort ButtonCount = 26;
    private const ushort GamepadType = 1;

    private static readonly HashSet<uint> _attached = [];

    private readonly GCHandle<VirtualGamepad> _self;
    private void* _joystick;

    private VirtualGamepad(GamepadModel model)
    {
        _self = unsafe (new GCHandle<VirtualGamepad>(this));

        SDLHints.Set(NativeNames.JoystickAllowBackgroundEvents, "1");
        Id = AttachToSDL(model);

        if (Id == 0)
        {
            _self.Dispose();
            throw new InvalidOperationException("SDL could not attach a virtual gamepad. Start the engine with the gamepads on first.");
        }

        _ = _attached.Add(Id);
        _joystick = SDLVirtualJoystick.Open(Id);
    }

    internal ushort HighFrequencyRumble { get; private set; }

    internal uint Id { get; }

    internal ushort LeftTriggerRumble { get; private set; }

    internal Color? Light { get; private set; }

    internal ushort LowFrequencyRumble { get; private set; }

    internal int PlayerIndex => unsafe (SDLVirtualJoystick.PlayerIndexOf(_joystick));

    internal ushort RightTriggerRumble { get; private set; }

    internal int RumbleCalls { get; private set; }

    internal int TriggerRumbleCalls { get; private set; }

    public void Dispose()
    {
        Detach();
        SDLHints.Forget(NativeNames.JoystickAllowBackgroundEvents);

        _self.Dispose();
    }

    internal static VirtualGamepad Attach() => Attach(GamepadModel.Default);

    internal static VirtualGamepad Attach(GamepadModel model) => new(model);

    internal static VirtualGamepad AttachBeforeEngine()
    {
        if (SDL3.Failed(SDL3.InitSubSystem(SDL_InitFlags.Gamepad), out string? reason))
            throw new InvalidOperationException($"SDL could not start the gamepads before the engine ({reason}).");

        return Attach();
    }

    internal static VirtualGamepad AttachTo(RunningLoop loop) => AttachTo(loop, GamepadModel.Default);

    internal static VirtualGamepad AttachTo(RunningLoop loop, GamepadModel model)
    {
        VirtualGamepad attached = Attach(model);
        DeliverEventsTo(loop);

        return attached;
    }

    internal static void DeliverEventsTo(RunningLoop loop)
    {
        SDL_Event e = default;

        while (unsafe (PollEvent(&e)))
        {
            if (!IsFromRealGamepad(in e))
                loop.Receive(in e);
        }
    }

    internal void Detach()
    {
        if (_joystick is null)
            return;

        unsafe
        {
            SDLVirtualJoystick.Close(_joystick);
        }

        _joystick = null;
        _ = SDLVirtualJoystick.Detach(Id);
    }

    internal void Move(GamepadAxis axis, short value) => ThrowIfRefused(unsafe (SDLVirtualJoystick.SetAxis(_joystick, (int)axis, value)));

    internal void Press(GamepadButton button) => ThrowIfRefused(unsafe (SDLVirtualJoystick.SetButton(_joystick, (int)button, true)));

    internal void Release(GamepadButton button) => ThrowIfRefused(unsafe (SDLVirtualJoystick.SetButton(_joystick, (int)button, false)));

    private uint AttachToSDL(GamepadModel model)
    {
        unsafe
        {
            fixed (byte* name = Encoding.UTF8.GetBytes($"{model.Name}\0"))
            {
                SDLVirtualJoystickDescription description = new()
                {
                    Version = (uint)sizeof(SDLVirtualJoystickDescription),
                    Type = GamepadType,
                    VendorId = model.Vendor,
                    ProductId = model.Product,
                    Axes = AxisCount,
                    Buttons = ButtonCount,
                    Name = name,
                    UserData = (void*)GCHandle<VirtualGamepad>.ToIntPtr(_self),
                    Rumble = model.HasMotors ? &OnRumble : null,
                    RumbleTriggers = model.HasMotors ? &OnRumbleTriggers : null,
                    SetLED = model.HasLight ? &OnLight : null
                };

                return SDLVirtualJoystick.Attach(&description);
            }
        }
    }

    private static bool IsFromRealGamepad(in SDL_Event e)
        => e.Type is >= SDL_EventType.GamepadAxisMotion and <= SDL_EventType.GamepadRemoved && !_attached.Contains(e.GamepadDevice.Which);

    private static void ThrowIfRefused(bool accepted)
    {
        if (!accepted)
            throw new InvalidOperationException("SDL refused the input of the virtual gamepad.");
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte OnLight(void* userData, byte red, byte green, byte blue)
    {
        VirtualGamepad gamepad = unsafe (From(userData));
        gamepad.Light = new Color(red, green, blue);

        return 1;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte OnRumble(void* userData, ushort lowFrequency, ushort highFrequency)
    {
        VirtualGamepad gamepad = unsafe (From(userData));

        gamepad.LowFrequencyRumble = lowFrequency;
        gamepad.HighFrequencyRumble = highFrequency;
        gamepad.RumbleCalls++;

        return 1;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static byte OnRumbleTriggers(void* userData, ushort left, ushort right)
    {
        VirtualGamepad gamepad = unsafe (From(userData));

        gamepad.LeftTriggerRumble = left;
        gamepad.RightTriggerRumble = right;
        gamepad.TriggerRumbleCalls++;

        return 1;
    }

    /// <safety>
    /// <paramref name="userData"/> must be the handle of a virtual gamepad that is not disposed yet.
    /// </safety>
    private static unsafe VirtualGamepad From(void* userData) => unsafe (GCHandle<VirtualGamepad>.FromIntPtr((nint)userData)).Target;

    /// <safety>
    /// <paramref name="e"/> must be null or point to an event SDL can write.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_PollEvent")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool PollEvent(SDL_Event* e);
}
