using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Order")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;
    
    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetAllOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting orders - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllOrdersQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrderById(Guid id)
    {
        _logger.LogInformation("Getting order with ID: {OrderId}", id);
        var order = await _mediator.Send(new GetOrderByIdQuery(id));
        if (order == null)
        {
            _logger.LogWarning("Order with ID: {OrderId} not found", id);
            return NotFound();
        }
        return Ok(order);
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateOrder([FromBody] CreateOrderDto orderDto)
    {
        _logger.LogInformation("Creating new order for customer: {CustomerName}", orderDto.CustomerName);
        var orderId = await _mediator.Send(new CreateOrderCommand(orderDto));
        _logger.LogInformation("Order created with ID: {OrderId}", orderId);
        return CreatedAtAction(nameof(GetOrderById), new { id = orderId }, orderId);
    }
    
    [HttpPatch("{id}/status")]
    public async Task<ActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusDto statusDto)
    {
        _logger.LogInformation("Updating status for order ID: {OrderId} to {Status}", id, statusDto.Status);
        var result = await _mediator.Send(new UpdateOrderStatusCommand(id, statusDto.Status));
        if (!result)
        {
            _logger.LogWarning("Order with ID: {OrderId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Order status updated successfully for ID: {OrderId}", id);
        return NoContent();
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateOrder(Guid id, [FromBody] UpdateOrderDto orderDto)
    {
        _logger.LogInformation("Updating order with ID: {OrderId}", id);
        var result = await _mediator.Send(new UpdateOrderCommand(id, orderDto));
        if (!result)
        {
            _logger.LogWarning("Order with ID: {OrderId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Order with ID: {OrderId} updated successfully", id);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteOrder(Guid id)
    {
        _logger.LogInformation("Deleting order with ID: {OrderId}", id);
        var result = await _mediator.Send(new DeleteOrderCommand(id));
        if (!result)
        {
            _logger.LogWarning("Order with ID: {OrderId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Order with ID: {OrderId} deleted successfully", id);
        return NoContent();
    }
}

public class UpdateOrderStatusDto
{
    public string Status { get; set; } = string.Empty;
}
