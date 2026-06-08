using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.CrmIntegration.Filters;
using Nop.Plugin.Misc.CrmIntegration.Models;
using Nop.Services.Customers;

namespace Nop.Plugin.Misc.CrmIntegration.Controllers;

/// <summary>
/// Represents a secured REST API for nopCommerce customers
/// </summary>
[ServiceFilter(typeof(ApiKeyAuthorizationFilter))]
public class CustomerApiController : Controller
{
    #region Fields

    private readonly ICustomerService _customerService;

    #endregion

    #region Ctor

    public CustomerApiController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    #endregion

    #region Utilities

    private static CustomerApiModel MapCustomer(Customer customer)
    {
        return new CustomerApiModel
        {
            Id = customer.Id,
            Email = customer.Email,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Active = customer.Active,
            CreatedOnUtc = customer.CreatedOnUtc
        };
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets a paged list of registered customers
    /// </summary>
    /// <param name="page">Page index (zero-based)</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>JSON list of customers</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 0, int pageSize = 20)
    {
        if (page < 0)
            page = 0;

        if (pageSize <= 0)
            pageSize = 20;

        var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName);

        if (registeredRole is null)
            return Ok(Array.Empty<CustomerApiModel>());

        var customers = await _customerService.GetAllCustomersAsync(
            customerRoleIds: new[] { registeredRole.Id },
            pageIndex: page,
            pageSize: pageSize);

        var models = customers.Select(MapCustomer).ToList();

        return Ok(models);
    }

    /// <summary>
    /// Gets a customer by identifier
    /// </summary>
    /// <param name="id">Customer identifier</param>
    /// <returns>JSON customer or 404 when not found</returns>
    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);

        if (customer is null || customer.Deleted)
            return NotFound();

        return Ok(MapCustomer(customer));
    }

    #endregion
}
