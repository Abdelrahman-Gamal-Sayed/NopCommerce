using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.CrmIntegration.Models;

/// <summary>
/// Represents the CRM integration configuration model
/// </summary>
public record ConfigurationModel : BaseNopModel
{
    /// <summary>
    /// Gets or sets the Dataverse environment URL
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.CrmIntegration.Fields.EnvironmentUrl")]
    public string EnvironmentUrl { get; set; }

    /// <summary>
    /// Gets or sets the Azure AD tenant identifier
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.CrmIntegration.Fields.TenantId")]
    public string TenantId { get; set; }

    /// <summary>
    /// Gets or sets the application (client) identifier
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.CrmIntegration.Fields.ClientId")]
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the application client secret
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.CrmIntegration.Fields.ClientSecret")]
    public string ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets the API key used to secure the Customer REST API
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.CrmIntegration.Fields.ApiKey")]
    public string ApiKey { get; set; }
}
