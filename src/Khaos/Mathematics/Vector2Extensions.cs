// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// Adds to <see cref="Vector2"/> what a 2D game often needs.
/// </summary>
/// <remarks>
/// Directions are the ones of the screen, where Y goes down, so <c>Vector2.Up</c> is (0, -1).
/// </remarks>
public static class Vector2Extensions
{
    extension(Vector2)
    {
        /// <summary>
        /// A move of 1 down, (0, 1).
        /// </summary>
        public static Vector2 Down => new(0f, 1f);

        /// <summary>
        /// A move of 1 to the left, (-1, 0).
        /// </summary>
        public static Vector2 Left => new(-1f, 0f);

        /// <summary>
        /// A move of 1 to the right, (1, 0).
        /// </summary>
        public static Vector2 Right => new(1f, 0f);

        /// <summary>
        /// A move of 1 up, (0, -1).
        /// </summary>
        public static Vector2 Up => new(0f, -1f);

        /// <summary>
        /// Gives how much to turn to go from one direction to another, by the shorter way.
        /// </summary>
        /// <param name="from">The first direction.</param>
        /// <param name="to">The second direction.</param>
        /// <returns>The angle, from -180° to 180°. It is positive clockwise.</returns>
        public static Angle AngleBetween(Vector2 from, Vector2 to)
            => Angle.FromRadians(MathF.Atan2(Vector2.Cross(from, to), Vector2.Dot(from, to)));

        /// <summary>
        /// Creates a vector that points in a direction.
        /// </summary>
        /// <param name="direction">The direction. 0° is to the right, and it goes clockwise.</param>
        /// <param name="length">The length of the vector. 1 by default.</param>
        /// <returns>The vector.</returns>
        public static Vector2 FromAngle(Angle direction, float length = 1f)
        {
            (float sin, float cos) = MathF.SinCos(direction.Radians);
            return new(cos * length, sin * length);
        }
    }

    extension(Vector2 vector)
    {
        /// <summary>
        /// The direction of the vector. 0° is to the right, and it goes clockwise.
        /// </summary>
        public Angle Angle => Angle.FromRadians(MathF.Atan2(vector.Y, vector.X));

        /// <summary>
        /// The vector after a quarter turn clockwise.
        /// </summary>
        public Vector2 PerpendicularClockwise => new(-vector.Y, vector.X);

        /// <summary>
        /// The vector after a quarter turn counterclockwise.
        /// </summary>
        public Vector2 PerpendicularCounterClockwise => new(vector.Y, -vector.X);

        /// <summary>
        /// Shortens the vector when it is too long, such as to limit a speed. Its direction stays the same.
        /// </summary>
        /// <param name="maxLength">The longest that it can be.</param>
        /// <returns>The vector, shorter when it was too long.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLength"/> is negative or not a number.</exception>
        public Vector2 ClampLength(float maxLength)
        {
            if (float.IsNaN(maxLength))
                throw new ArgumentOutOfRangeException(nameof(maxLength), maxLength, "The maximum length must be a number.");

            ArgumentOutOfRangeException.ThrowIfNegative(maxLength);

            float lengthSquared = vector.LengthSquared();

            if (lengthSquared <= maxLength * maxLength)
                return vector;

            return vector * (maxLength / MathF.Sqrt(lengthSquared));
        }

        /// <summary>
        /// Checks whether two vectors are almost the same.
        /// </summary>
        /// <param name="other">The other vector.</param>
        /// <param name="tolerance">How far apart they can be, on X and on Y.</param>
        /// <returns><see langword="true"/> when they are close enough.</returns>
        public bool IsApproximately(Vector2 other, float tolerance)
            => MathF.Abs(vector.X - other.X) <= tolerance && MathF.Abs(vector.Y - other.Y) <= tolerance;

        /// <summary>
        /// Moves toward another vector, without going past it.
        /// </summary>
        /// <remarks>
        /// Call it at each step, such as to reach a speed little by little.
        /// </remarks>
        /// <param name="target">The vector to reach.</param>
        /// <param name="maxDistance">The most to move this time.</param>
        /// <returns>The new vector.</returns>
        public Vector2 MoveTowards(Vector2 target, float maxDistance)
        {
            Vector2 delta = target - vector;
            float distance = delta.Length();

            if (distance <= maxDistance || distance == 0f)
                return target;

            return vector + (delta * (maxDistance / distance));
        }

        /// <summary>
        /// Gives the same direction, with a length of 1.
        /// </summary>
        /// <remarks>
        /// A vector of 0 stays at 0, such as when the player presses nothing. <see cref="Vector2.Normalize(Vector2)"/>
        /// gives something that is not a number there.
        /// </remarks>
        /// <returns>The direction, or 0 when there is none.</returns>
        public Vector2 NormalizeOrZero()
        {
            float length = vector.Length();
            return length > 0f ? vector / length : Vector2.Zero;
        }

        /// <summary>
        /// Turns the vector.
        /// </summary>
        /// <param name="angle">How much to turn, clockwise.</param>
        /// <returns>The new vector.</returns>
        public Vector2 Rotate(Angle angle)
        {
            (float sin, float cos) = MathF.SinCos(angle.Radians);
            return new((vector.X * cos) - (vector.Y * sin), (vector.X * sin) + (vector.Y * cos));
        }
    }
}
