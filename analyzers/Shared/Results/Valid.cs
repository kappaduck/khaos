// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Shared.Results;

internal readonly record struct Valid<T>(T Value, ImmutableArray<Diagnostic> Diagnostics) where T : class;
