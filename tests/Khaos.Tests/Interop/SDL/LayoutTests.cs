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

    public static IEnumerable<Func<(Type Type, int Size)>> Sizes()
    {
        yield return () => (typeof(Point), 8);
        yield return () => (typeof(PointI), 8);
        yield return () => (typeof(Rect), 16);
        yield return () => (typeof(RectI), 16);
        yield return () => (typeof(Size), 8);
        yield return () => (typeof(SizeI), 8);
        yield return () => (typeof(SDL_DisplayMode), DisplayModeFieldsBeforeInternal + nint.Size);
        yield return () => (typeof(Color), 4);
        yield return () => (typeof(SDL_FColor), 16);
        yield return () => (typeof(SDL_Vertex), 32);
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
    public async Task ColorShouldStoreItsRGBAInTheOrderOfSDLColor()
    {
        Color[] color = [new(1, 2, 3, 4)];

        byte[] expected = [1, 2, 3, 4];

        byte[] fields = unsafe (MemoryMarshal.Cast<Color, byte>(color)).ToArray();

        await fields.Should().BeEquivalentTo(expected, EqualityComparer<byte>.Default, CollectionOrdering.Matching);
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
