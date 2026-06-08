using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Misc.CrmIntegration.Infrastructure;

/// <summary>
/// Represents plugin route provider
/// </summary>
public class RouteProvider : IRouteProvider
{
    /// <summary>
    /// Register routes
    /// </summary>
    /// <param name="endpointRouteBuilder">Route builder</param>
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: CrmIntegrationDefaults.ConfigurationRouteName,
            pattern: "Admin/CrmIntegration/Configure",
            defaults: new { controller = "CrmIntegrationAdmin", action = "Configure", area = AreaNames.ADMIN });

        endpointRouteBuilder.MapControllerRoute(
            name: CrmIntegrationDefaults.GetCustomersRouteName,
            pattern: "api/customers",
            defaults: new { controller = "CustomerApi", action = "GetAll" });

        endpointRouteBuilder.MapControllerRoute(
            name: CrmIntegrationDefaults.GetCustomerByIdRouteName,
            pattern: "api/customers/{id:int}",
            defaults: new { controller = "CustomerApi", action = "GetById" });
    }

    /// <summary>
    /// Gets a priority of route provider
    /// </summary>
    public int Priority => 0;
}
