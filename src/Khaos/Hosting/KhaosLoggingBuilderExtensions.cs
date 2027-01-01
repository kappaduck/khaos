// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// Sets up how the logs of the game look.
/// </summary>
public static class KhaosLoggingBuilderExtensions
{
    extension(ILoggingBuilder logging)
    {
        /// <summary>
        /// Changes how the logs look, in the terminal and in the console of the browser.
        /// </summary>
        /// <remarks>
        /// The <c>logging:console</c> section of the settings wins over what you set here.
        /// </remarks>
        /// <param name="configure">Changes the options.</param>
        /// <returns>The same builder, to keep setting up the logs.</returns>
        public ILoggingBuilder ConfigureConsole(Action<ConsoleLogOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(logging);
            ArgumentNullException.ThrowIfNull(configure);

            _ = logging.Services.Configure(configure);
            return logging;
        }
    }
}
