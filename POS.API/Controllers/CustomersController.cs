using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Customer")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CustomersController> _logger;
    
    public CustomersController(IMediator mediator, ILogger<CustomersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerDto>>> GetAllCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting customers - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllCustomersQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetCustomerById(Guid id)
    {
        _logger.LogInformation("Getting customer with ID: {CustomerId}", id);
        var customer = await _mediator.Send(new GetCustomerByIdQuery(id));
        if (customer == null)
        {
            _logger.LogWarning("Customer with ID: {CustomerId} not found", id);
            return NotFound();
        }
        return Ok(customer);
    }
    
    [HttpGet("by-phone/{phoneNumber}")]
    public async Task<ActionResult<CustomerDto>> GetCustomerByPhoneNumber(string phoneNumber)
    {
        _logger.LogInformation("Getting customer with phone number: {PhoneNumber}", phoneNumber);
        var customer = await _mediator.Send(new GetCustomerByPhoneNumberQuery(phoneNumber));
        if (customer == null)
        {
            return NotFound();
        }
        return Ok(customer);
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateCustomer([FromBody] CreateCustomerDto customerDto)
    {
        _logger.LogInformation("Creating new customer: {FirstName} {LastName}", customerDto.FirstName, customerDto.LastName);
        var customerId = await _mediator.Send(new CreateCustomerCommand(customerDto));
        _logger.LogInformation("Customer created with ID: {CustomerId}", customerId);
        return CreatedAtAction(nameof(GetCustomerById), new { id = customerId }, customerId);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCustomer(Guid id, [FromBody] UpdateCustomerDto customerDto)
    {
        _logger.LogInformation("Updating customer with ID: {CustomerId}", id);
        var result = await _mediator.Send(new UpdateCustomerCommand(id, customerDto));
        if (!result)
        {
            _logger.LogWarning("Customer with ID: {CustomerId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Customer with ID: {CustomerId} updated successfully", id);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCustomer(Guid id)
    {
        _logger.LogInformation("Deleting customer with ID: {CustomerId}", id);
        var result = await _mediator.Send(new DeleteCustomerCommand(id));
        if (!result)
        {
            _logger.LogWarning("Customer with ID: {CustomerId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Customer with ID: {CustomerId} deleted successfully", id);
        return NoContent();
    }
}
