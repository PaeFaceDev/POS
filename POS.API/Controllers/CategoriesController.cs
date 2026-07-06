using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Category")]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CategoriesController> _logger;
    
    public CategoriesController(IMediator mediator, ILogger<CategoriesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<CategoryDto>>> GetAllCategories([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting categories - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllCategoriesQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetActiveCategories()
    {
        _logger.LogInformation("Getting active categories");
        var categories = await _mediator.Send(new GetActiveCategoriesQuery());
        return Ok(categories);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetCategoryById(Guid id)
    {
        _logger.LogInformation("Getting category with ID: {CategoryId}", id);
        var category = await _mediator.Send(new GetCategoryByIdQuery(id));
        if (category == null)
        {
            _logger.LogWarning("Category with ID: {CategoryId} not found", id);
            return NotFound();
        }
        return Ok(category);
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateCategory([FromBody] CreateCategoryDto categoryDto)
    {
        _logger.LogInformation("Creating new category: {CategoryName}", categoryDto.Name);
        var categoryId = await _mediator.Send(new CreateCategoryCommand(categoryDto));
        _logger.LogInformation("Category created with ID: {CategoryId}", categoryId);
        return CreatedAtAction(nameof(GetCategoryById), new { id = categoryId }, categoryId);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCategory(Guid id, [FromBody] UpdateCategoryDto categoryDto)
    {
        _logger.LogInformation("Updating category with ID: {CategoryId}", id);
        var result = await _mediator.Send(new UpdateCategoryCommand(id, categoryDto));
        if (!result)
        {
            _logger.LogWarning("Category with ID: {CategoryId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Category with ID: {CategoryId} updated successfully", id);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(Guid id)
    {
        _logger.LogInformation("Deleting category with ID: {CategoryId}", id);
        var result = await _mediator.Send(new DeleteCategoryCommand(id));
        if (!result)
        {
            _logger.LogWarning("Category with ID: {CategoryId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Category with ID: {CategoryId} deleted successfully", id);
        return NoContent();
    }
}
