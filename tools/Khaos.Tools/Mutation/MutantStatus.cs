// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tools.Mutation;

internal enum MutantStatus
{
    Pending,
    Killed,
    Survived,
    NoCoverage,
    Timeout,
    RuntimeError,
    CompileError,
    Ignored,
}
