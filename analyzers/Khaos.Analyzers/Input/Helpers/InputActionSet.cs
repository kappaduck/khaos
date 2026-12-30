// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;

namespace KappaDuck.Khaos.Analyzers.Input.Helpers;

internal sealed record InputActionSet(string Name, string FullName, string? Namespace, string Accessibility, EquatableArray<InputAction> Actions);
