// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tools.Mutation;

internal sealed record CheckRunCreation(string Name, string HeadSha, string Status, string Conclusion, CheckRunOutput Output);
