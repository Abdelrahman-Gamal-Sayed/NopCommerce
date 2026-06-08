using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.CrmIntegration.Services;
using Nop.Services.Events;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.CrmIntegration.Infrastructure;

/// <summary>
/// Represents an event consumer that creates a Dataverse contact after customer registration
/// </summary>
internal class CrmRegistrationEventConsumer : IConsumer<CustomerRegisteredEvent>
{
    #region Fields

    private readonly ICrmContactService _crmContactService;
    private readonly ILogger _logger;

    #endregion

    #region Ctor

    public CrmRegistrationEventConsumer(ICrmContactService crmContactService,
        ILogger logger)
    {
        _crmContactService = crmContactService;
        _logger = logger;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Handle the customer registered event
    /// </summary>
    /// <param name="eventMessage">Event message</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task HandleEventAsync(CustomerRegisteredEvent eventMessage)
    {
        if (!_crmContactService.IsConfigured)
            return;

        var customer = eventMessage.Customer;

        if (customer is null || string.IsNullOrWhiteSpace(customer.Email))
            return;

        try
        {
            await _crmContactService.CreateContactAsync(customer.FirstName, customer.LastName, customer.Email);
        }
        catch (Exception exception)
        {
            await _logger.ErrorAsync(
                $"CRM Integration: failed to create contact for customer #{customer.Id}.",
                exception);
        }
    }

    #endregion
}
