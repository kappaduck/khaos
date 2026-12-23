// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Shared.Results;

internal readonly union Result<T>(T, Diagnostic) where T : notnull;
