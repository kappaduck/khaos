// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tools.Mutation;

internal sealed record Mutant(string MutatorName, MutantLocation Location, MutantStatus Status, string? Replacement = null);
