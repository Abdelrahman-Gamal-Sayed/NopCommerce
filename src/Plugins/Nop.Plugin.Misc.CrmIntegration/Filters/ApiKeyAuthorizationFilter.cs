using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Nop.Plugin.Misc.CrmIntegration.Filters;

/// <summary>
/// Represents a filter that validates the X-Api-Key header for the Customer REST API
/// </summary>
public class ApiKeyAuthorizationFilter : IAsyncActionFilter
{
    #region Fields

    private readonly CrmIntegrationSettings _settings;

    #endregion

    #region Ctor

    public ApiKeyAuthorizationFilter(CrmIntegrationSettings settings)
    {
        _settings = settings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Called before the action executes, after model binding is complete
    /// </summary>
    /// <param name="context">Action executing context</param>
    /// <param name="next">Action execution delegate</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(CrmIntegrationDefaults.ApiKeyHeader, out var providedApiKey) ||
            string.IsNullOrWhiteSpace(_settings.ApiKey) ||
            !string.Equals(providedApiKey.ToString(), _settings.ApiKey, StringComparison.Ordinal))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        return next();
    }

    #endregion
}
