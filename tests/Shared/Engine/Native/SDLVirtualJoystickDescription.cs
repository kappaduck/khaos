// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Runtime.InteropServices;

namespace KappaDuck.Khaos.Testing.Engine.Native;

[StructLayout(LayoutKind.Sequential)]
internal struct SDLVirtualJoystickDescription
{
    public uint Version;
    public ushort Type;
    public ushort Padding;
    public ushort VendorId;
    public ushort ProductId;
    public ushort Axes;
    public ushort Buttons;
    public ushort Balls;
    public ushort Hats;
    public ushort Touchpads;
    public ushort Sensors;
    public ushort Padding2;
    public ushort Padding3;
    public uint ButtonMask;
    public uint AxisMask;
    public byte* Name;
    public void* TouchpadDescriptions;
    public void* SensorDescriptions;
    public void* UserData;
    public void* Update;
    public void* SetPlayerIndex;
    public delegate* unmanaged[Cdecl]<void*, ushort, ushort, byte> Rumble;
    public delegate* unmanaged[Cdecl]<void*, ushort, ushort, byte> RumbleTriggers;
    public delegate* unmanaged[Cdecl]<void*, byte, byte, byte, byte> SetLED;
    public void* SendEffect;
    public void* SetSensorsEnabled;
    public void* Cleanup;
}
