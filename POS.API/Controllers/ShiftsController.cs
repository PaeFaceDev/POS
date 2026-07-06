using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Shift")]
public class ShiftsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ShiftsController> _logger;
    
    public ShiftsController(IMediator mediator, ILogger<ShiftsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<ShiftDto>>> GetAllShifts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting shifts - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllShiftsQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ShiftDto>> GetShiftById(Guid id)
    {
        _logger.LogInformation("Getting shift with ID: {ShiftId}", id);
        var shift = await _mediator.Send(new GetShiftByIdQuery(id));
        if (shift == null)
        {
            _logger.LogWarning("Shift with ID: {ShiftId} not found", id);
            return NotFound();
        }
        return Ok(shift);
    }
    
    [HttpGet("open/{employeeId}")]
    public async Task<ActionResult<ShiftDto>> GetOpenShiftByEmployee(Guid employeeId)
    {
        _logger.LogInformation("Getting open shift for employee: {EmployeeId}", employeeId);
        var shift = await _mediator.Send(new GetOpenShiftByEmployeeQuery(employeeId));
        if (shift == null)
        {
            return NotFound();
        }
        return Ok(shift);
    }
    
    [HttpPost("open")]
    public async Task<ActionResult<Guid>> OpenShift([FromBody] OpenShiftDto shiftDto)
    {
        _logger.LogInformation("Opening shift for employee: {EmployeeId}", shiftDto.EmployeeId);
        var shiftId = await _mediator.Send(new OpenShiftCommand(shiftDto));
        _logger.LogInformation("Shift opened with ID: {ShiftId}", shiftId);
        return CreatedAtAction(nameof(GetShiftById), new { id = shiftId }, shiftId);
    }
    
    [HttpPost("{id}/close")]
    public async Task<ActionResult> CloseShift(Guid id, [FromBody] CloseShiftDto shiftDto)
    {
        _logger.LogInformation("Closing shift with ID: {ShiftId}", id);
        var result = await _mediator.Send(new CloseShiftCommand(id, shiftDto));
        if (!result)
        {
            _logger.LogWarning("Shift with ID: {ShiftId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Shift with ID: {ShiftId} closed successfully", id);
        return NoContent();
    }
}
