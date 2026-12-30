// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace KappaDuck.Khaos.Interop.Web;

[SupportedOSPlatform("browser")]
[ExcludeFromCodeCoverage(Justification = "It runs in the browser only, where the tests never run.")]
internal static partial class Browser
{
#if NET12_0_OR_GREATER
    [JSImport("log", "khaos")]
    internal static partial void Log(int level, string line);

    [JSImport("ended", "khaos")]
    internal static partial void ShowEnded();

    [JSImport("failed", "khaos")]
    internal static partial void ShowFailed(string exception);
#else
    private static JSFunctionBinding? _ended;
    private static JSFunctionBinding? _failed;
    private static JSFunctionBinding? _log;

    internal static void Log(int level, string line)
    {
        _log ??= JSFunctionBinding.BindJSFunction("log", "khaos", [JSMarshalerType.Discard, JSMarshalerType.Int32, JSMarshalerType.String]);

        Span<JSMarshalerArgument> arguments = stackalloc JSMarshalerArgument[4];
        arguments[0].Initialize();
        arguments[1].Initialize();
        arguments[2].ToJS(level);
        arguments[3].ToJS(line);

        JSFunctionBinding.InvokeJS(_log, arguments);
    }

    internal static void ShowEnded()
    {
        _ended ??= JSFunctionBinding.BindJSFunction("ended", "khaos", [JSMarshalerType.Discard]);

        Span<JSMarshalerArgument> arguments = stackalloc JSMarshalerArgument[2];

        arguments[0].Initialize();
        arguments[1].Initialize();

        JSFunctionBinding.InvokeJS(_ended, arguments);
    }

    internal static void ShowFailed(string exception)
    {
        _failed ??= JSFunctionBinding.BindJSFunction("failed", "khaos", [JSMarshalerType.Discard, JSMarshalerType.String]);

        Span<JSMarshalerArgument> arguments = stackalloc JSMarshalerArgument[3];
        arguments[0].Initialize();
        arguments[1].Initialize();
        arguments[2].ToJS(exception);

        JSFunctionBinding.InvokeJS(_failed, arguments);
    }
#endif
}
