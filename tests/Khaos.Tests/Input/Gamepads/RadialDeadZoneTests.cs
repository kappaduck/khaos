// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Gamepads;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Input.Gamepads;

internal sealed class RadialDeadZoneTests
{
    private const float Tolerance = 0.0001f;

    [Test]
    public async Task ApplyShouldReturnZeroForAStickAtRest()
    {
        Vector2 stick = RadialDeadZone.Apply(Vector2.Zero, 0.15f);

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task ApplyShouldReturnZeroInsideTheDeadZone()
    {
        Vector2 drift = new(0.1f, -0.05f);

        Vector2 stick = RadialDeadZone.Apply(drift, 0.15f);

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task ApplyShouldReturnZeroOnTheEdgeOfTheDeadZone()
    {
        Vector2 onEdge = new(0.15f, 0f);

        Vector2 stick = RadialDeadZone.Apply(onEdge, 0.15f);

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task ApplyShouldReturnOneForAStickPushedAllTheWay()
    {
        Vector2 stick = RadialDeadZone.Apply(Vector2.UnitX, 0.15f);

        await stick.X.Should().BeCloseTo(1f, Tolerance);
    }

    [Test]
    public async Task ApplyShouldStartFromZeroJustPastTheDeadZone()
    {
        Vector2 justPast = new(0.16f, 0f);

        Vector2 stick = RadialDeadZone.Apply(justPast, 0.15f);

        await stick.X.Should().BeCloseTo(0.01f / 0.85f, Tolerance);
    }

    [Test]
    public async Task ApplyShouldReturnHalfwayBetweenTheDeadZoneAndTheEdge()
    {
        Vector2 halfway = new(0.6f, 0f);

        Vector2 stick = RadialDeadZone.Apply(halfway, 0.2f);

        await stick.X.Should().BeCloseTo(0.5f, Tolerance);
    }

    [Test]
    public async Task ApplyShouldKeepTheDirectionOfTheStick()
    {
        Vector2 downLeft = new(-0.5f, 0.5f);

        Vector2 stick = RadialDeadZone.Apply(downLeft, 0.15f);

        await Vector2.Normalize(stick).X.Should().BeCloseTo(Vector2.Normalize(downLeft).X, Tolerance);
    }

    [Test]
    public async Task ApplyShouldCutACircleAndNotASquare()
    {
        Vector2 diagonalInsideSquare = new(0.14f, 0.14f);

        Vector2 stick = RadialDeadZone.Apply(diagonalInsideSquare, 0.15f);

        await stick.Length().Should().BeGreaterThan(0f);
    }

    [Test]
    public async Task ApplyShouldNeverReturnMoreThanOne()
    {
        Vector2 corner = new(1f, 1f);

        Vector2 stick = RadialDeadZone.Apply(corner, 0.15f);

        await stick.Length().Should().BeCloseTo(1f, Tolerance);
    }

    [Test]
    public async Task ApplyShouldReturnTheStickWhenThereIsNoDeadZone()
    {
        Vector2 halfway = new(0.5f, 0f);

        Vector2 stick = RadialDeadZone.Apply(halfway, 0f);

        await stick.Should().BeEqualTo(halfway);
    }
}
