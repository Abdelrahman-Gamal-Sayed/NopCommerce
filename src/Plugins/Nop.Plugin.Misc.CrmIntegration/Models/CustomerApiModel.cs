namespace Nop.Plugin.Misc.CrmIntegration.Models;

/// <summary>
/// Represents a customer data transfer object for the REST API
/// </summary>
public class CustomerApiModel
{
    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the email address
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the first name
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Gets or sets the last name
    /// </summary>
    public string LastName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the customer is active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the customer was created
    /// </summary>
    public DateTime CreatedOnUtc { get; set; }
}
