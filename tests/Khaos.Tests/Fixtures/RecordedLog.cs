// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed record RecordedLog(string Category, LogLevel Level, string Message);
