using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Payment")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PaymentsController> _logger;
    
    public PaymentsController(IMediator mediator, ILogger<PaymentsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<PaymentDto>>> GetAllPayments([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting payments - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllPaymentsQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentDto>> GetPaymentById(Guid id)
    {
        _logger.LogInformation("Getting payment with ID: {PaymentId}", id);
        var payment = await _mediator.Send(new GetPaymentByIdQuery(id));
        if (payment == null)
        {
            _logger.LogWarning("Payment with ID: {PaymentId} not found", id);
            return NotFound();
        }
        return Ok(payment);
    }
    
    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> GetPaymentsByOrderId(Guid orderId)
    {
        _logger.LogInformation("Getting payments for order: {OrderId}", orderId);
        var payments = await _mediator.Send(new GetPaymentsByOrderIdQuery(orderId));
        return Ok(payments);
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreatePayment([FromBody] CreatePaymentDto paymentDto)
    {
        _logger.LogInformation("Creating payment for order: {OrderId}", paymentDto.OrderId);
        var paymentId = await _mediator.Send(new CreatePaymentCommand(paymentDto));
        _logger.LogInformation("Payment created with ID: {PaymentId}", paymentId);
        return CreatedAtAction(nameof(GetPaymentById), new { id = paymentId }, paymentId);
    }
}
