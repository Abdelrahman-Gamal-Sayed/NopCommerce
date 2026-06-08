using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Plugin.Misc.CrmIntegration.Services;
using Nop.Services.Common;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Models.Customer;

namespace Nop.Plugin.Misc.CrmIntegration.Filters;

/// <summary>
/// Represents an action filter that checks Dataverse for an existing contact during customer registration
/// </summary>
public class CrmRegistrationActionFilter : IAsyncActionFilter
{
    #region Fields

    private readonly ICrmContactService _crmContactService;
    private readonly ILocalizationService _localizationService;
    private readonly IPluginService _pluginService;

    #endregion

    #region Ctor

    public CrmRegistrationActionFilter(ICrmContactService crmContactService,
        ILocalizationService localizationService,
        IPluginService pluginService)
    {
        _crmContactService = crmContactService;
        _localizationService = localizationService;
        _pluginService = pluginService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Called before the action executes, after model binding is complete
    /// </summary>
    /// <param name="context">Action executing context</param>
    /// <param name="next">Action execution delegate</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!HttpMethods.IsPost(context.HttpContext.Request.Method))
        {
            await next();
            return;
        }

        if (context.ActionDescriptor is not ControllerActionDescriptor actionDescriptor ||
            !string.Equals(actionDescriptor.ControllerName, "Customer", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(actionDescriptor.ActionName, "Register", StringComparison.OrdinalIgnoreCase))
        {
            await next();
            return;
        }

        var pluginDescriptor = await _pluginService.GetPluginDescriptorBySystemNameAsync<IMiscPlugin>(
            CrmIntegrationDefaults.SystemName,
            LoadPluginsMode.InstalledOnly);

        if (pluginDescriptor is null || !_crmContactService.IsConfigured)
        {
            await next();
            return;
        }

        var registerModel = context.ActionArguments.Values.OfType<RegisterModel>().FirstOrDefault();

        if (registerModel is null || string.IsNullOrWhiteSpace(registerModel.Email))
        {
            await next();
            return;
        }

        if (await _crmContactService.ContactExistsByEmailAsync(registerModel.Email))
        {
            var message = await _localizationService.GetResourceAsync("Plugins.Misc.CrmIntegration.Register.ContactExists");
            context.ModelState.AddModelError(nameof(RegisterModel.Email), message);
        }

        await next();
    }

    #endregion
}
