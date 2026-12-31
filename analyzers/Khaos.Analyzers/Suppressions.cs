// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers;

internal static class Suppressions
{
    internal static readonly SuppressionDescriptor InitializedMember = new("KHS101", "CS8618", "Initialize gives it a value, and Khaos calls Initialize before everything else of the game.");
}
