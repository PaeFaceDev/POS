using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Commands;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "Product")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProductsController> _logger;
    
    public ProductsController(IMediator mediator, ILogger<ProductsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetAllProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        _logger.LogInformation("Getting products - Page: {Page}, PageSize: {PageSize}", page, pageSize);
        var result = await _mediator.Send(new GetAllProductsQuery { Page = page, PageSize = pageSize });
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProductById(Guid id)
    {
        _logger.LogInformation("Getting product with ID: {ProductId}", id);
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            _logger.LogWarning("Product with ID: {ProductId} not found", id);
            return NotFound();
        }
        return Ok(product);
    }
    
    [HttpGet("barcode/{barcode}")]
    public async Task<ActionResult<ProductDto>> GetProductByBarcode(string barcode)
    {
        _logger.LogInformation("Getting product with barcode: {Barcode}", barcode);
        var product = await _mediator.Send(new GetProductByBarcodeQuery(barcode));
        if (product == null)
        {
            _logger.LogWarning("Product with barcode: {Barcode} not found", barcode);
            return NotFound();
        }
        return Ok(product);
    }
    
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateProduct([FromBody] CreateProductDto productDto)
    {
        _logger.LogInformation("Creating new product: {ProductName}", productDto.Name);
        var productId = await _mediator.Send(new CreateProductCommand(productDto));
        _logger.LogInformation("Product created with ID: {ProductId}", productId);
        return CreatedAtAction(nameof(GetProductById), new { id = productId }, productId);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductDto productDto)
    {
        _logger.LogInformation("Updating product with ID: {ProductId}", id);
        var result = await _mediator.Send(new UpdateProductCommand(id, productDto));
        if (!result)
        {
            _logger.LogWarning("Product with ID: {ProductId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Product with ID: {ProductId} updated successfully", id);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(Guid id)
    {
        _logger.LogInformation("Deleting product with ID: {ProductId}", id);
        var result = await _mediator.Send(new DeleteProductCommand(id));
        if (!result)
        {
            _logger.LogWarning("Product with ID: {ProductId} not found", id);
            return NotFound();
        }
        _logger.LogInformation("Product with ID: {ProductId} deleted successfully", id);
        return NoContent();
    }
}
