// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// Sets up a game in <c>Program.cs</c>, one part at a time.
/// </summary>
public static class KhaosApplicationBuilderExtensions
{
    extension(KhaosApplicationBuilder builder)
    {
        /// <summary>
        /// Changes how Khaos starts.
        /// </summary>
        /// <remarks>
        /// The <c>engine</c> section of the settings wins over what you set here.
        /// </remarks>
        /// <param name="configure">Changes the options.</param>
        /// <returns>The same builder, to keep setting up the game.</returns>
        public KhaosApplicationBuilder ConfigureEngine(Action<EngineOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(configure);

            _ = builder.Services.Configure(configure);
            return builder;
        }

        /// <summary>
        /// Changes how the game is drawn, such as the way it fits the window.
        /// </summary>
        /// <remarks>
        /// The <c>graphics</c> section of the settings wins over what you set here.
        /// </remarks>
        /// <param name="configure">Changes the options.</param>
        /// <returns>The same builder, to keep setting up the game.</returns>
        public KhaosApplicationBuilder ConfigureGraphics(Action<GraphicsOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(configure);

            _ = builder.Services.Configure(configure);
            return builder;
        }

        /// <summary>
        /// Changes how the game reads the player, such as the dead zone of the sticks.
        /// </summary>
        /// <remarks>
        /// The <c>input</c> section of the settings wins over what you set here.
        /// </remarks>
        /// <param name="configure">Changes the options.</param>
        /// <returns>The same builder, to keep setting up the game.</returns>
        public KhaosApplicationBuilder ConfigureInput(Action<InputOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(configure);

            _ = builder.Services.Configure(configure);
            return builder;
        }

        /// <summary>
        /// Changes which logs are kept, and where they go.
        /// </summary>
        /// <remarks>
        /// The <c>logging</c> section of the settings wins over what you set here.
        /// </remarks>
        /// <param name="configure">Changes the logs.</param>
        /// <returns>The same builder, to keep setting up the game.</returns>
        public KhaosApplicationBuilder ConfigureLogging(Action<ILoggingBuilder> configure)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(configure);

            configure(builder.Logging);
            return builder;
        }

        /// <summary>
        /// Changes the game loop, such as how many fixed steps it takes per second.
        /// </summary>
        /// <remarks>
        /// The <c>loop</c> section of the settings wins over what you set here, except for
        /// <see cref="LoopOptions.FixedRate"/>, which only your code can set.
        /// </remarks>
        /// <param name="configure">Changes the options.</param>
        /// <returns>The same builder, to keep setting up the game.</returns>
        public KhaosApplicationBuilder ConfigureLoop(Action<LoopOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(configure);

            _ = builder.Services.Configure(configure);
            return builder;
        }

        /// <summary>
        /// Changes how the window opens, such as its title.
        /// </summary>
        /// <remarks>
        /// The <c>window</c> section of the settings wins over what you set here.
        /// </remarks>
        /// <param name="configure">Changes the options.</param>
        /// <returns>The same builder, to keep setting up the game.</returns>
        public KhaosApplicationBuilder ConfigureWindow(Action<WindowOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(configure);

            _ = builder.Services.Configure(configure);
            return builder;
        }
    }
}
