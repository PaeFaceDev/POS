using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Employee")]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EmployeesController> _logger;
    
    public EmployeesController(IMediator mediator, ILogger<EmployeesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<EmployeeDto>>> GetAllEmployees([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting employees - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllEmployeesQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployeeById(Guid id)
    {
        _logger.LogInformation("Getting employee with ID: {EmployeeId}", id);
        var employee = await _mediator.Send(new GetEmployeeByIdQuery(id));
        if (employee == null)
        {
            _logger.LogWarning("Employee with ID: {EmployeeId} not found", id);
            return NotFound();
        }
        return Ok(employee);
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateEmployee([FromBody] CreateEmployeeDto employeeDto)
    {
        _logger.LogInformation("Creating new employee: {FirstName} {LastName}", employeeDto.FirstName, employeeDto.LastName);
        var employeeId = await _mediator.Send(new CreateEmployeeCommand(employeeDto));
        _logger.LogInformation("Employee created with ID: {EmployeeId}", employeeId);
        return CreatedAtAction(nameof(GetEmployeeById), new { id = employeeId }, employeeId);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeDto employeeDto)
    {
        _logger.LogInformation("Updating employee with ID: {EmployeeId}", id);
        var result = await _mediator.Send(new UpdateEmployeeCommand(id, employeeDto));
        if (!result)
        {
            _logger.LogWarning("Employee with ID: {EmployeeId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Employee with ID: {EmployeeId} updated successfully", id);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteEmployee(Guid id)
    {
        _logger.LogInformation("Deleting employee with ID: {EmployeeId}", id);
        var result = await _mediator.Send(new DeleteEmployeeCommand(id));
        if (!result)
        {
            _logger.LogWarning("Employee with ID: {EmployeeId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Employee with ID: {EmployeeId} deleted successfully", id);
        return NoContent();
    }
    
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        _logger.LogInformation("Login attempt for username: {Username}", loginDto.Username);
        var result = await _mediator.Send(new LoginCommand(loginDto));
        if (result == null)
        {
            _logger.LogWarning("Login failed for username: {Username}", loginDto.Username);
            return Unauthorized();
        }
        _logger.LogInformation("Login successful for username: {Username}", loginDto.Username);
        return Ok(result);
    }
}
