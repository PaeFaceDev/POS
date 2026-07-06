using MediatR;
using POS.Application.Commands;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Domain.ValueObjects;

namespace POS.Application.Handlers;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public UpdateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null)
            return false;
        
        product.Name = request.Product.Name;
        product.Description = request.Product.Description;
        product.Price = new Price(request.Product.Price, request.Product.Currency);
        product.StockQuantity = request.Product.StockQuantity;
        product.Barcode = request.Product.Barcode;
        product.ImageUrl = request.Product.ImageUrl;
        product.LowStockThreshold = request.Product.LowStockThreshold;
        product.IsActive = request.Product.IsActive;
        product.CategoryId = request.Product.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;
        
        await _productRepository.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}
