using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.CrmIntegration.Models;
using Nop.Plugin.Misc.CrmIntegration.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.CrmIntegration.Controllers;

/// <summary>
/// Represents the CRM integration admin controller
/// </summary>
[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public class CrmIntegrationAdminController : BasePluginController
{
    #region Fields

    private readonly ICrmContactService _crmContactService;
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly ISettingService _settingService;
    private readonly CrmIntegrationSettings _settings;

    #endregion

    #region Ctor

    public CrmIntegrationAdminController(ICrmContactService crmContactService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        ISettingService settingService,
        CrmIntegrationSettings settings)
    {
        _crmContactService = crmContactService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _settingService = settingService;
        _settings = settings;
    }

    #endregion

    #region Utilities

    private ConfigurationModel PrepareConfigurationModel()
    {
        return new ConfigurationModel
        {
            EnvironmentUrl = _settings.EnvironmentUrl,
            TenantId = _settings.TenantId,
            ClientId = _settings.ClientId,
            ClientSecret = _settings.ClientSecret,
            ApiKey = _settings.ApiKey
        };
    }

    private async Task ApplySettingsAsync(ConfigurationModel model)
    {
        _settings.EnvironmentUrl = model.EnvironmentUrl?.Trim();
        _settings.TenantId = model.TenantId?.Trim();
        _settings.ClientId = model.ClientId?.Trim();
        _settings.ClientSecret = model.ClientSecret?.Trim();
        _settings.ApiKey = model.ApiKey?.Trim();

        await _settingService.SaveSettingAsync(_settings);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Displays the configuration page
    /// </summary>
    /// <returns>Configuration view</returns>
    public IActionResult Configure()
    {
        return View("~/Plugins/Misc.CrmIntegration/Views/Configure.cshtml", PrepareConfigurationModel());
    }

    /// <summary>
    /// Saves plugin configuration
    /// </summary>
    /// <param name="model">Configuration model</param>
    /// <returns>Configuration view</returns>
    [HttpPost, ActionName("Configure")]
    [FormValueRequired("save")]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!ModelState.IsValid)
            return Configure();

        await ApplySettingsAsync(model);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return Configure();
    }

    /// <summary>
    /// Tests the Dataverse connection using the submitted credentials
    /// </summary>
    /// <param name="model">Configuration model</param>
    /// <returns>Configuration view</returns>
    [HttpPost, ActionName("Configure")]
    [FormValueRequired("test-connection")]
    public async Task<IActionResult> TestConnection(ConfigurationModel model)
    {
        await ApplySettingsAsync(model);

        if (!_crmContactService.IsConfigured)
        {
            _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Plugins.Misc.CrmIntegration.TestConnection.Failed"));
            return Configure();
        }

        var (success, _) = await _crmContactService.TestConnectionAsync();

        if (success)
            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Misc.CrmIntegration.TestConnection.Success"));
        else
            _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Plugins.Misc.CrmIntegration.TestConnection.Failed"));

        return Configure();
    }

    #endregion
}
