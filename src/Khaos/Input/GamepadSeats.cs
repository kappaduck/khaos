// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input.Gamepads;
using KappaDuck.Khaos.Interop.SDL.Marshalling;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Collections;
using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// The seats of the gamepads. Each seat is a <see cref="Gamepad"/> that lasts for the whole game, whether a gamepad sits
/// in it or not.
/// </summary>
/// <remarks>
/// The first gamepad takes seat 0, the next one seat 1.
/// </remarks>
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(DebugView))]
public sealed partial class GamepadSeats : IReadOnlyList<Gamepad>
{
    private readonly Gamepad[] _gamepads = new Gamepad[SeatAssigner.Count];
    private readonly bool[] _unannounced = new bool[SeatAssigner.Count];
    private readonly SeatAssigner _seats = new();

    private ILogger _logger = NullLogger.Instance;

    internal GamepadSeats()
    {
        for (int seat = 0; seat < SeatAssigner.Count; seat++)
            _gamepads[seat] = new Gamepad(seat);
    }

    /// <summary>
    /// Gets how many gamepads are connected right now.
    /// </summary>
    public int ConnectedCount
    {
        get
        {
            int connected = 0;

            foreach (Gamepad gamepad in _gamepads)
            {
                if (gamepad.Connected)
                    connected++;
            }

            return connected;
        }
    }

    /// <summary>
    /// Gets the number of seats, which is 4. It does not change when a gamepad comes or leaves.
    /// </summary>
    public int Count => SeatAssigner.Count;

    /// <summary>
    /// Gets the gamepad of the first seat that has one, for a game with a single player. While no gamepad is connected,
    /// it is the empty seat 0, which reads as at rest.
    /// </summary>
    public Gamepad FirstConnected
    {
        get
        {
            foreach (Gamepad gamepad in _gamepads)
            {
                if (gamepad.Connected)
                    return gamepad;
            }

            return _gamepads[0];
        }
    }

    /// <summary>
    /// Gets the gamepad of a seat, from 0.
    /// </summary>
    /// <param name="seat">The number of the seat.</param>
    /// <exception cref="ArgumentOutOfRangeException">No seat has this number.</exception>
    public Gamepad this[int seat]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(seat);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(seat, SeatAssigner.Count);

            return _gamepads[seat];
        }
    }

    /// <summary>
    /// Goes through the seats in order, connected or not.
    /// </summary>
    /// <returns>An enumerator over the seats.</returns>
    public Enumerator GetEnumerator() => new(_gamepads);

    IEnumerator<Gamepad> IEnumerable<Gamepad>.GetEnumerator() => GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    internal void AdvanceRumble(float seconds)
    {
        foreach (Gamepad gamepad in _gamepads)
            gamepad.AdvanceRumble(seconds);
    }

    internal void Apply(in Event e)
    {
        if (e.TryGetValue(out GamepadAxisMoved moved))
        {
            Find(moved.Seat)?.Move(moved.Axis, moved.Value);
        }
        else if (e.TryGetValue(out GamepadButtonPressed pressed))
        {
            Find(pressed.Seat)?.Press(pressed.Button);
        }
        else if (e.TryGetValue(out GamepadButtonReleased released))
        {
            Find(released.Seat)?.Release(released.Button);
        }
        else if (e.TryGetValue(out GamepadConnected connected))
        {
            Find(connected.Seat)?.Connect();
        }
        else if (e.TryGetValue(out GamepadDisconnected disconnected))
        {
            Find(disconnected.Seat)?.Disconnect();
        }
    }

    internal void BeginStep()
    {
        foreach (Gamepad gamepad in _gamepads)
            gamepad.BeginStep();
    }

    internal void Configure(GamepadOptions options, ILogger logger)
    {
        _logger = logger;

        foreach (Gamepad gamepad in _gamepads)
        {
            gamepad.DeadZone = options.DeadZone;
            gamepad.RumbleStrength = options.RumbleStrength;
        }
    }

    internal void DetachAll()
    {
        for (int seat = 0; seat < SeatAssigner.Count; seat++)
        {
            _gamepads[seat].StopRumble();
            _gamepads[seat].Disconnect();

            Release(seat);
        }
    }

    internal void EndFrame()
    {
        foreach (Gamepad gamepad in _gamepads)
            gamepad.EndFrame();
    }

    internal void EndStep()
    {
        foreach (Gamepad gamepad in _gamepads)
            gamepad.EndStep();
    }

    internal void ForgetPresses()
    {
        foreach (Gamepad gamepad in _gamepads)
            gamepad.ForgetPresses();
    }

    internal void PauseRumble()
    {
        foreach (Gamepad gamepad in _gamepads)
            gamepad.PauseRumble();
    }

    internal void Release(int seat)
    {
        _gamepads[seat].Detach();
        _seats.Vacate(seat);

        _unannounced[seat] = false;
    }

    internal void SeatPluggedGamepads()
    {
        using OwnedBuffer<uint> plugged = SDL3.GetGamepads(out _);

        foreach (uint device in plugged.Span)
        {
            if (_seats.Full)
                return;

            int seat = Open(device);

            if (seat == SeatAssigner.None)
                continue;

            _gamepads[seat].Connect();
            _unannounced[seat] = true;
        }
    }

    internal bool TrySeat(in SDL_Event native, out int seat)
    {
        uint device = native.GamepadDevice.Which;
        seat = native.Type == SDL_EventType.GamepadAdded ? SeatOnArrival(device) : _seats.SeatOf(device);

        return seat != SeatAssigner.None;
    }

    private int SeatOnArrival(uint device)
    {
        int seat = _seats.SeatOf(device);

        if (seat == SeatAssigner.None)
            return Open(device);

        if (!_unannounced[seat])
            return SeatAssigner.None;

        _unannounced[seat] = false;
        return seat;
    }

    private int Open(uint device)
    {
        SDL_Gamepad* handle = SDL3.OpenGamepad(device);

        if (SDL3.Failed(handle is not null, out string? reason))
        {
            NotOpened(_logger, reason);
            return SeatAssigner.None;
        }

        GamepadIdentity identity = unsafe (IdentityOf(handle));
        int seat = _seats.Assign(device, in identity);

        if (seat == SeatAssigner.None)
        {
            unsafe
            {
                SDL3.CloseGamepad(handle);
            }

            NoFreeSeat(_logger, SeatAssigner.Count);
            return SeatAssigner.None;
        }

        unsafe
        {
            _gamepads[seat].Attach(handle);
        }

        return seat;
    }

    /// <safety>
    /// <paramref name="handle"/> must be a gamepad SDL opened that is not closed yet.
    /// </safety>
    private static unsafe GamepadIdentity IdentityOf(SDL_Gamepad* handle)
    {
        unsafe
        {
            string name = SDL3.GetGamepadName(handle) ?? string.Empty;
            string? serial = SDL3.GetGamepadSerial(handle);

            return new GamepadIdentity(SDL3.GetGamepadVendor(handle), SDL3.GetGamepadProduct(handle), name, string.IsNullOrEmpty(serial) ? null : serial);
        }
    }

    private Gamepad? Find(int seat) => (uint)seat < SeatAssigner.Count ? _gamepads[seat] : null;

    [LoggerMessage(Level = LogLevel.Warning, Message = "A gamepad was plugged in, but the {Seats} seats are taken. The game does not read it.")]
    private static partial void NoFreeSeat(ILogger logger, int seats);

    [LoggerMessage(Level = LogLevel.Warning, Message = "A gamepad was plugged in, but it could not be opened ({Reason}). The game reads it if it connects again.")]
    private static partial void NotOpened(ILogger logger, string reason);

    /// <summary>
    /// Goes through the seats of a <see cref="GamepadSeats"/>.
    /// </summary>
    public struct Enumerator : IEnumerator<Gamepad>
    {
        private readonly Gamepad[] _gamepads;
        private int _index;

        internal Enumerator(Gamepad[] gamepads)
        {
            _gamepads = gamepads;
            _index = -1;
        }

        /// <summary>
        /// Gets the gamepad of the current seat.
        /// </summary>
        public readonly Gamepad Current => _gamepads[_index];

        readonly object IEnumerator.Current => Current;

        /// <summary>
        /// Does nothing, since the enumerator holds nothing to release.
        /// </summary>
        public readonly void Dispose()
        {
        }

        /// <summary>
        /// Moves to the next seat.
        /// </summary>
        /// <returns><see langword="true"/> while a seat is left.</returns>
        public bool MoveNext() => ++_index < _gamepads.Length;

        /// <summary>
        /// Goes back before the first seat.
        /// </summary>
        public void Reset() => _index = -1;
    }

    internal sealed class DebugView(GamepadSeats gamepads)
    {
        [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
        public Gamepad[] Gamepads => [.. gamepads._gamepads];
    }
}
