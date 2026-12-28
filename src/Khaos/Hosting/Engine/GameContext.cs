// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed record GameContext(AssetLibrary Assets, GameClock Clock, InputDevices Input, Window Window);
