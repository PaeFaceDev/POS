using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Promotion")]
public class PromotionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PromotionsController> _logger;
    
    public PromotionsController(IMediator mediator, ILogger<PromotionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<PromotionDto>>> GetAllPromotions([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting promotions - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllPromotionsQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<PromotionDto>>> GetActivePromotions()
    {
        _logger.LogInformation("Getting active promotions");
        var promotions = await _mediator.Send(new GetActivePromotionsQuery());
        return Ok(promotions);
    }
    
    [HttpGet("applicable")]
    public async Task<ActionResult<IEnumerable<PromotionDto>>> GetApplicablePromotions([FromQuery] decimal totalAmount)
    {
        _logger.LogInformation("Getting applicable promotions for total amount: {TotalAmount}", totalAmount);
        var promotions = await _mediator.Send(new GetApplicablePromotionsQuery(totalAmount));
        return Ok(promotions);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<PromotionDto>> GetPromotionById(Guid id)
    {
        _logger.LogInformation("Getting promotion with ID: {PromotionId}", id);
        var promotion = await _mediator.Send(new GetPromotionByIdQuery(id));
        if (promotion == null)
        {
            _logger.LogWarning("Promotion with ID: {PromotionId} not found", id);
            return NotFound();
        }
        return Ok(promotion);
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreatePromotion([FromBody] CreatePromotionDto promotionDto)
    {
        _logger.LogInformation("Creating new promotion: {PromotionName}", promotionDto.Name);
        var promotionId = await _mediator.Send(new CreatePromotionCommand(promotionDto));
        _logger.LogInformation("Promotion created with ID: {PromotionId}", promotionId);
        return CreatedAtAction(nameof(GetPromotionById), new { id = promotionId }, promotionId);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdatePromotion(Guid id, [FromBody] UpdatePromotionDto promotionDto)
    {
        _logger.LogInformation("Updating promotion with ID: {PromotionId}", id);
        var result = await _mediator.Send(new UpdatePromotionCommand(id, promotionDto));
        if (!result)
        {
            _logger.LogWarning("Promotion with ID: {PromotionId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Promotion with ID: {PromotionId} updated successfully", id);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeletePromotion(Guid id)
    {
        _logger.LogInformation("Deleting promotion with ID: {PromotionId}", id);
        var result = await _mediator.Send(new DeletePromotionCommand(id));
        if (!result)
        {
            _logger.LogWarning("Promotion with ID: {PromotionId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Promotion with ID: {PromotionId} deleted successfully", id);
        return NoContent();
    }
}
