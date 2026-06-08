using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Misc.CrmIntegration;

/// <summary>
/// Represents the CRM integration plugin
/// </summary>
public class CrmIntegrationPlugin : BasePlugin, IMiscPlugin
{
    #region Fields

    private readonly ILocalizationService _localizationService;
    private readonly INopUrlHelper _nopUrlHelper;
    private readonly ISettingService _settingService;

    #endregion

    #region Ctor

    public CrmIntegrationPlugin(ILocalizationService localizationService,
        INopUrlHelper nopUrlHelper,
        ISettingService settingService)
    {
        _localizationService = localizationService;
        _nopUrlHelper = nopUrlHelper;
        _settingService = settingService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets a configuration page URL
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return _nopUrlHelper.RouteUrl(CrmIntegrationDefaults.ConfigurationRouteName);
    }

    /// <summary>
    /// Install the plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new CrmIntegrationSettings());

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.Misc.CrmIntegration.Configuration"] = "CRM Integration configuration",
            ["Plugins.Misc.CrmIntegration.Fields.EnvironmentUrl"] = "Environment URL",
            ["Plugins.Misc.CrmIntegration.Fields.EnvironmentUrl.Hint"] = "Enter the Dataverse environment URL (for example, https://org.crm4.dynamics.com).",
            ["Plugins.Misc.CrmIntegration.Fields.TenantId"] = "Tenant ID",
            ["Plugins.Misc.CrmIntegration.Fields.TenantId.Hint"] = "Enter the Azure AD tenant identifier.",
            ["Plugins.Misc.CrmIntegration.Fields.ClientId"] = "Client ID",
            ["Plugins.Misc.CrmIntegration.Fields.ClientId.Hint"] = "Enter the application (client) identifier from app registration.",
            ["Plugins.Misc.CrmIntegration.Fields.ClientSecret"] = "Client secret",
            ["Plugins.Misc.CrmIntegration.Fields.ClientSecret.Hint"] = "Enter the application client secret.",
            ["Plugins.Misc.CrmIntegration.Fields.ApiKey"] = "API key",
            ["Plugins.Misc.CrmIntegration.Fields.ApiKey.Hint"] = "Enter the API key required in the X-Api-Key header for the Customer REST API.",
            ["Plugins.Misc.CrmIntegration.TestConnection"] = "Test connection",
            ["Plugins.Misc.CrmIntegration.TestConnection.Success"] = "Successfully connected to Dataverse.",
            ["Plugins.Misc.CrmIntegration.TestConnection.Failed"] = "Failed to connect to Dataverse. Check your credentials and application user permissions.",
            ["Plugins.Misc.CrmIntegration.Register.ContactExists"] = "A contact with this email address already exists in CRM."
        });

        await base.InstallAsync();
    }

    /// <summary>
    /// Uninstall the plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<CrmIntegrationSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Misc.CrmIntegration");

        await base.UninstallAsync();
    }

    #endregion
}
