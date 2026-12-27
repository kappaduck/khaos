// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.Web;
using System.Runtime.Versioning;

namespace KappaDuck.Khaos.Hosting.Logging.Console;

[SupportedOSPlatform("browser")]
internal sealed class BrowserConsole(string timestampFormat) : IConsole
{
    public void Write(in ConsoleEntry entry) => Browser.Log((int)entry.Level, ConsoleLine.Format(in entry, timestampFormat, false));
}
