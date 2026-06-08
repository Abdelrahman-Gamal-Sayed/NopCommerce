using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.CrmIntegration;

/// <summary>
/// Represents CRM integration plugin settings
/// </summary>
public class CrmIntegrationSettings : ISettings
{
    /// <summary>
    /// Gets or sets the Dataverse environment URL
    /// </summary>
    public string EnvironmentUrl { get; set; }

    /// <summary>
    /// Gets or sets the Azure AD tenant identifier
    /// </summary>
    public string TenantId { get; set; }

    /// <summary>
    /// Gets or sets the application (client) identifier
    /// </summary>
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the application client secret
    /// </summary>
    public string ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets the API key used to secure the Customer REST API
    /// </summary>
    public string ApiKey { get; set; }
}
