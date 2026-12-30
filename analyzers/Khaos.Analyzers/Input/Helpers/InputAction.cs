// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;

namespace KappaDuck.Khaos.Analyzers.Input.Helpers;

internal sealed record InputAction(string Name, string Kind, bool Documented, EquatableArray<string> Bindings);
