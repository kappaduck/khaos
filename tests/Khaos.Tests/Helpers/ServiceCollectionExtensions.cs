// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Tests.Helpers;

internal static class ServiceCollectionExtensions
{
    extension(ServiceCollection services)
    {
        internal TOptions Bind<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions>(Action<IServiceCollection, IConfiguration> register, Dictionary<string, string?> settings) where TOptions : class
            => services.Bind<TOptions>(register, new ConfigurationBuilder().AddInMemoryCollection(settings).Build());

        internal TOptions Bind<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TOptions>(Action<IServiceCollection, IConfiguration> register, IConfiguration configuration) where TOptions : class
        {
            register(services, configuration);

            using ServiceProvider provider = services.BuildServiceProvider();
            return provider.GetRequiredService<IOptions<TOptions>>().Value;
        }
    }
}
