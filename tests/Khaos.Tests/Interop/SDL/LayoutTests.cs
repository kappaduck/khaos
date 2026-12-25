// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Interop.SDL;

internal sealed class LayoutTests
{
    private const int DisplayModeFieldsBeforeInternal = 32;
    private const int UserEventFieldsBeforeData = 24;

    public static IEnumerable<Func<(Type Type, int Size)>> Sizes()
    {
        yield return () => (typeof(Color), 4);
        yield return () => (typeof(Point), 8);
        yield return () => (typeof(PointI), 8);
        yield return () => (typeof(Rect), 16);
        yield return () => (typeof(RectI), 16);
        yield return () => (typeof(Size), 8);
        yield return () => (typeof(SizeI), 8);
        yield return () => (typeof(SDL_DisplayEvent), 32);
        yield return () => (typeof(SDL_DisplayMode), DisplayModeFieldsBeforeInternal + nint.Size);
        yield return () => (typeof(SDL_Event), 128);
        yield return () => (typeof(SDL_FColor), 16);
        yield return () => (typeof(SDL_GamepadAxisEvent), 32);
        yield return () => (typeof(SDL_GamepadButtonEvent), 24);
        yield return () => (typeof(SDL_GamepadDeviceEvent), 24);
        yield return () => (typeof(SDL_KeyboardEvent), 40);
        yield return () => (typeof(SDL_MouseButtonEvent), 40);
        yield return () => (typeof(SDL_MouseMotionEvent), 48);
        yield return () => (typeof(SDL_MouseWheelEvent), 56);
        yield return () => (typeof(SDL_UserEvent), UserEventFieldsBeforeData + (2 * nint.Size));
        yield return () => (typeof(SDL_Vertex), 32);
        yield return () => (typeof(SDL_WindowEvent), 32);
    }

    [Test]
    [MethodDataSource(nameof(Sizes))]
    public async Task StructShouldHaveTheSizeOfItsSDLStruct(Type type, int expected)
    {
        int size = RuntimeHelpers.SizeOf(type.TypeHandle);

        await size.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task DisplayModePixelDensityShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_DisplayMode>()];
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(16), 1.5f);

        SDL_DisplayMode mode = unsafe (MemoryMarshal.Read<SDL_DisplayMode>(native));

        await mode.PixelDensity.Should().BeEqualTo(1.5f);
    }

    [Test]
    public async Task DisplayModeRefreshRateShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_DisplayMode>()];
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(20), 144f);

        SDL_DisplayMode mode = unsafe (MemoryMarshal.Read<SDL_DisplayMode>(native));

        await mode.RefreshRate.Should().BeEqualTo(144f);
    }

    [Test]
    public async Task DisplayEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_DisplayEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.DisplayAdded);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(16), 7);

        SDL_DisplayEvent display = unsafe (MemoryMarshal.Read<SDL_DisplayEvent>(native));

        await (display.Type, display.DisplayID).Should().BeEqualTo((SDL_EventType.DisplayAdded, 7u));
    }

    [Test]
    public async Task GamepadAxisEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_GamepadAxisEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.GamepadAxisMotion);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(16), 7);
        native[20] = 3;

        BinaryPrimitives.WriteInt16LittleEndian(native.AsSpan(24), -1200);

        SDL_GamepadAxisEvent axis = unsafe (MemoryMarshal.Read<SDL_GamepadAxisEvent>(native));

        await (axis.Type, axis.Which, axis.Axis, axis.Value)
            .Should().BeEqualTo((SDL_EventType.GamepadAxisMotion, 7u, (byte)3, (short)-1200));
    }

    [Test]
    public async Task GamepadButtonEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_GamepadButtonEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.GamepadButtonDown);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(16), 7);

        native[20] = 3;

        SDL_GamepadButtonEvent button = unsafe (MemoryMarshal.Read<SDL_GamepadButtonEvent>(native));

        await (button.Type, button.Which, button.Button).Should().BeEqualTo((SDL_EventType.GamepadButtonDown, 7u, (byte)3));
    }

    [Test]
    public async Task GamepadDeviceEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_GamepadDeviceEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.GamepadAdded);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(16), 7);

        SDL_GamepadDeviceEvent device = unsafe (MemoryMarshal.Read<SDL_GamepadDeviceEvent>(native));

        await (device.Type, device.Which).Should().BeEqualTo((SDL_EventType.GamepadAdded, 7u));
    }

    [Test]
    public async Task KeyboardEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_KeyboardEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.KeyDown);
        BinaryPrimitives.WriteInt32LittleEndian(native.AsSpan(24), 44);

        native[37] = 1;

        SDL_KeyboardEvent key = unsafe (MemoryMarshal.Read<SDL_KeyboardEvent>(native));

        await (key.Type, key.Scancode, key.Repeat).Should().BeEqualTo((SDL_EventType.KeyDown, 44, (byte)1));
    }

    [Test]
    public async Task MouseButtonEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_MouseButtonEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.MouseButtonDown);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(16), 7);

        native[24] = 3;
        native[26] = 2;

        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(28), 320f);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(32), 180f);

        SDL_MouseButtonEvent button = unsafe (MemoryMarshal.Read<SDL_MouseButtonEvent>(native));

        await (button.Type, button.WindowID, button.Button, button.Clicks, button.X, button.Y)
            .Should().BeEqualTo((SDL_EventType.MouseButtonDown, 7u, (byte)3, (byte)2, 320f, 180f));
    }

    [Test]
    public async Task MouseMotionEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_MouseMotionEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.MouseMotion);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(16), 7);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(28), 320f);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(32), 180f);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(36), 4f);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(40), -2f);

        SDL_MouseMotionEvent motion = unsafe (MemoryMarshal.Read<SDL_MouseMotionEvent>(native));

        await (motion.Type, motion.WindowID, motion.X, motion.Y, motion.XRel, motion.YRel)
            .Should().BeEqualTo((SDL_EventType.MouseMotion, 7u, 320f, 180f, 4f, -2f));
    }

    [Test]
    public async Task MouseWheelEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_MouseWheelEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.MouseWheel);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(16), 7);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(24), 1f);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(28), -3f);
        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(32), (uint)SDL_MouseWheelDirection.Flipped);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(36), 320f);
        BinaryPrimitives.WriteSingleLittleEndian(native.AsSpan(40), 180f);

        SDL_MouseWheelEvent wheel = unsafe (MemoryMarshal.Read<SDL_MouseWheelEvent>(native));

        await (wheel.Type, wheel.WindowID, wheel.X, wheel.Y, wheel.Direction, wheel.MouseX, wheel.MouseY)
            .Should().BeEqualTo((SDL_EventType.MouseWheel, 7u, 1f, -3f, SDL_MouseWheelDirection.Flipped, 320f, 180f));
    }

    [Test]
    public async Task UserEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_UserEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.User);
        BinaryPrimitives.WriteInt32LittleEndian(native.AsSpan(20), 42);

        SDL_UserEvent user = unsafe (MemoryMarshal.Read<SDL_UserEvent>(native));

        await (user.Type, user.Code).Should().BeEqualTo((SDL_EventType.User, 42));
    }

    [Test]
    public async Task WindowEventShouldBeReadWhereSDLWritesIt()
    {
        byte[] native = new byte[Unsafe.SizeOf<SDL_WindowEvent>()];

        BinaryPrimitives.WriteUInt32LittleEndian(native.AsSpan(0), (uint)SDL_EventType.WindowResized);
        BinaryPrimitives.WriteInt32LittleEndian(native.AsSpan(20), 1280);
        BinaryPrimitives.WriteInt32LittleEndian(native.AsSpan(24), 720);

        SDL_WindowEvent window = unsafe (MemoryMarshal.Read<SDL_WindowEvent>(native));

        await (window.Type, window.Data1, window.Data2).Should().BeEqualTo((SDL_EventType.WindowResized, 1280, 720));
    }

    [Test]
    public async Task ColorShouldStoreItsRGBAInTheOrderOfSDLColor()
    {
        Color[] color = [new(1, 2, 3, 4)];

        byte[] expected = [1, 2, 3, 4];

        byte[] fields = unsafe (MemoryMarshal.Cast<Color, byte>(color)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<byte>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task PointShouldStoreItsCoordinatesInTheOrderOfSDLFPoint()
    {
        Point[] point = [new(1, 2)];
        float[] expected = [1, 2];

        float[] fields = unsafe (MemoryMarshal.Cast<Point, float>(point)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<float>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task PointIShouldStoreItsCoordinatesInTheOrderOfSDLPoint()
    {
        PointI[] point = [new(1, 2)];
        int[] expected = [1, 2];

        int[] fields = unsafe (MemoryMarshal.Cast<PointI, int>(point)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RectShouldStoreItsFieldsInTheOrderOfSDLFRect()
    {
        Rect[] rect = [new(1, 2, 3, 4)];
        float[] expected = [1, 2, 3, 4];

        float[] fields = unsafe (MemoryMarshal.Cast<Rect, float>(rect)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<float>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RectIShouldStoreItsFieldsInTheOrderOfSDLRect()
    {
        RectI[] rect = [new(1, 2, 3, 4)];
        int[] expected = [1, 2, 3, 4];

        int[] fields = unsafe (MemoryMarshal.Cast<RectI, int>(rect)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task SizeShouldStoreTheWidthBeforeTheHeight()
    {
        Size[] value = [new(1, 2)];
        float[] expected = [1, 2];

        float[] fields = unsafe (MemoryMarshal.Cast<Size, float>(value)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<float>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task SizeIShouldStoreTheWidthBeforeTheHeight()
    {
        SizeI[] value = [new(1, 2)];
        int[] expected = [1, 2];

        int[] fields = unsafe (MemoryMarshal.Cast<SizeI, int>(value)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task FColorShouldStoreItsRGBAInTheOrderOfSDLFColor()
    {
        SDL_FColor[] color = [new(1f, 2f, 3f, 4f)];
        float[] expected = [1f, 2f, 3f, 4f];

        float[] fields = unsafe (MemoryMarshal.Cast<SDL_FColor, float>(color)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<float>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task FColorShouldTurnEachChannelOfAColorIntoAFractionOfOne()
    {
        SDL_FColor color = new(new Color(255, 0, 51, 255));

        await (color.R, color.G, color.B, color.A).Should().BeEqualTo((1f, 0f, 0.2f, 1f));
    }

    [Test]
    public async Task VertexShouldStoreThePositionThenTheColorThenTheTextureCoordinates()
    {
        SDL_Vertex[] vertex = [new(new Point(1f, 2f), new SDL_FColor(3f, 4f, 5f, 6f), new Point(7f, 8f))];
        float[] expected = [1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f];

        float[] fields = unsafe (MemoryMarshal.Cast<SDL_Vertex, float>(vertex)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<float>.Default, CollectionOrdering.Matching);
    }
}
