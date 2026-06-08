using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace Nop.Plugin.Misc.CrmIntegration.Services;

/// <summary>
/// Represents a Dataverse contact service
/// </summary>
public class CrmContactService : ICrmContactService
{
    #region Fields

    private readonly CrmIntegrationSettings _settings;

    #endregion

    #region Ctor

    public CrmContactService(CrmIntegrationSettings settings)
    {
        _settings = settings;
    }

    #endregion

    #region Utilities

    private ServiceClient CreateClient()
    {
        var connectionString = CrmIntegrationDefaults.BuildConnectionString(
            _settings.EnvironmentUrl,
            _settings.TenantId,
            _settings.ClientId,
            _settings.ClientSecret);

        return new ServiceClient(connectionString);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets a value indicating whether CRM integration is fully configured
    /// </summary>
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_settings.EnvironmentUrl) &&
        !string.IsNullOrWhiteSpace(_settings.TenantId) &&
        !string.IsNullOrWhiteSpace(_settings.ClientId) &&
        !string.IsNullOrWhiteSpace(_settings.ClientSecret);

    /// <summary>
    /// Determines whether a contact with the specified email exists in Dataverse
    /// </summary>
    /// <param name="email">Email address to search for</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains <c>true</c> if a contact exists; otherwise <c>false</c>.
    /// </returns>
    public async Task<bool> ContactExistsByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        using var client = CreateClient();

        if (!client.IsReady)
            throw new InvalidOperationException(client.LastError);

        var query = new QueryExpression("contact")
        {
            ColumnSet = new ColumnSet("contactid"),
            Criteria = new FilterExpression
            {
                Conditions =
                {
                    new ConditionExpression("emailaddress1", ConditionOperator.Equal, email.Trim())
                }
            },
            TopCount = 1
        };

        var result = await client.RetrieveMultipleAsync(query);

        return result.Entities.Count > 0;
    }

    /// <summary>
    /// Creates a contact in Dataverse
    /// </summary>
    /// <param name="firstName">Contact first name</param>
    /// <param name="lastName">Contact last name</param>
    /// <param name="email">Contact email address</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task CreateContactAsync(string firstName, string lastName, string email)
    {
        using var client = CreateClient();

        if (!client.IsReady)
            throw new InvalidOperationException(client.LastError);

        var contact = new Entity("contact")
        {
            ["firstname"] = firstName ?? string.Empty,
            ["lastname"] = lastName ?? string.Empty,
            ["emailaddress1"] = email
        };

        await client.CreateAsync(contact);
    }

    /// <summary>
    /// Tests the connection to Dataverse using the configured credentials
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a tuple where the first value indicates success
    /// and the second value contains an error message when unsuccessful.
    /// </returns>
    public Task<(bool Success, string ErrorMessage)> TestConnectionAsync()
    {
        using var client = CreateClient();

        return client.IsReady
            ? Task.FromResult<(bool, string)>((true, null))
            : Task.FromResult<(bool, string)>((false, client.LastError));
    }

    #endregion
}
