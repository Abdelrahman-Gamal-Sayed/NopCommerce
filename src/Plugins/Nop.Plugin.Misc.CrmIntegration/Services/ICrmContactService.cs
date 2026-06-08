namespace Nop.Plugin.Misc.CrmIntegration.Services;

/// <summary>
/// Represents a service for Dataverse contact operations
/// </summary>
public interface ICrmContactService
{
    /// <summary>
    /// Gets a value indicating whether CRM integration is fully configured
    /// </summary>
    bool IsConfigured { get; }

    /// <summary>
    /// Determines whether a contact with the specified email exists in Dataverse
    /// </summary>
    /// <param name="email">Email address to search for</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains <c>true</c> if a contact exists; otherwise <c>false</c>.
    /// </returns>
    Task<bool> ContactExistsByEmailAsync(string email);

    /// <summary>
    /// Creates a contact in Dataverse
    /// </summary>
    /// <param name="firstName">Contact first name</param>
    /// <param name="lastName">Contact last name</param>
    /// <param name="email">Contact email address</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task CreateContactAsync(string firstName, string lastName, string email);

    /// <summary>
    /// Tests the connection to Dataverse using the configured credentials
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a tuple where the first value indicates success
    /// and the second value contains an error message when unsuccessful.
    /// </returns>
    Task<(bool Success, string ErrorMessage)> TestConnectionAsync();
}
