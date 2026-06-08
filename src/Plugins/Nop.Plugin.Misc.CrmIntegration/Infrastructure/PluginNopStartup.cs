using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.CrmIntegration.Filters;
using Nop.Plugin.Misc.CrmIntegration.Services;

namespace Nop.Plugin.Misc.CrmIntegration.Infrastructure;

/// <summary>
/// Represents plugin dependency registration on application startup
/// </summary>
public class PluginNopStartup : INopStartup
{
    /// <summary>
    /// Add and configure services
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ICrmContactService, CrmContactService>();
        services.AddScoped<ApiKeyAuthorizationFilter>();
        services.AddScoped<CrmRegistrationActionFilter>();

        services.Configure<MvcOptions>(options =>
        {
            options.Filters.AddService<CrmRegistrationActionFilter>();
        });
    }

    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
    }

    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 1;
}
