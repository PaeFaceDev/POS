using MediatR;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Domain.ValueObjects;

namespace POS.Application.Handlers;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public CreateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var existingProduct = await _productRepository.GetBySkuAsync(request.Product.Sku);
        if (existingProduct != null)
            throw new InvalidOperationException($"Product with SKU {request.Product.Sku} already exists");
        
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Product.Name,
            Description = request.Product.Description,
            Price = new Price(request.Product.Price, request.Product.Currency),
            StockQuantity = request.Product.StockQuantity,
            Sku = request.Product.Sku,
            Barcode = request.Product.Barcode,
            ImageUrl = request.Product.ImageUrl,
            LowStockThreshold = request.Product.LowStockThreshold,
            IsActive = request.Product.IsActive,
            CategoryId = request.Product.CategoryId,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
        
        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
        
        return product.Id;
    }
}
