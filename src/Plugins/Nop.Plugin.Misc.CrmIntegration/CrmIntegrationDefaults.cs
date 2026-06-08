namespace Nop.Plugin.Misc.CrmIntegration;

/// <summary>
/// Represents CRM integration plugin constants
/// </summary>
public static class CrmIntegrationDefaults
{
    /// <summary>
    /// Gets the plugin system name
    /// </summary>
    public static string SystemName => "Misc.CrmIntegration";

    /// <summary>
    /// Gets the HTTP header name for API key authentication
    /// </summary>
    public static string ApiKeyHeader => "X-Api-Key";

    /// <summary>
    /// Gets the admin configuration route name
    /// </summary>
    public static string ConfigurationRouteName => "Plugin.Misc.CrmIntegration.Configure";

    /// <summary>
    /// Gets the route name for listing customers via the REST API
    /// </summary>
    public static string GetCustomersRouteName => "Plugin.Misc.CrmIntegration.GetCustomers";

    /// <summary>
    /// Gets the route name for retrieving a single customer via the REST API
    /// </summary>
    public static string GetCustomerByIdRouteName => "Plugin.Misc.CrmIntegration.GetCustomerById";

    /// <summary>
    /// Builds a Dataverse connection string for client secret authentication
    /// </summary>
    /// <param name="environmentUrl">Dataverse environment URL</param>
    /// <param name="tenantId">Azure AD tenant identifier</param>
    /// <param name="clientId">Application (client) identifier</param>
    /// <param name="clientSecret">Application client secret</param>
    /// <returns>Connection string for <c>ServiceClient</c></returns>
    /// <exception cref="ArgumentException">Thrown when a required parameter is missing</exception>
    public static string BuildConnectionString(string environmentUrl, string tenantId, string clientId, string clientSecret)
    {
        if (string.IsNullOrWhiteSpace(environmentUrl))
            throw new ArgumentException("Environment URL is required.", nameof(environmentUrl));

        if (string.IsNullOrWhiteSpace(tenantId))
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (string.IsNullOrWhiteSpace(clientId))
            throw new ArgumentException("Client ID is required.", nameof(clientId));

        if (string.IsNullOrWhiteSpace(clientSecret))
            throw new ArgumentException("Client secret is required.", nameof(clientSecret));

        var url = environmentUrl.Trim();

        if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
        {
            url = $"https://{url}";
        }

        return $"AuthType=ClientSecret;Url={url};ClientId={clientId};ClientSecret={clientSecret};TenantId={tenantId}";
    }
}
