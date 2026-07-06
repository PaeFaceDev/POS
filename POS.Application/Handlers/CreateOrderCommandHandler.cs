using MediatR;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Domain.ValueObjects;

namespace POS.Application.Handlers;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public CreateOrderCommandHandler(IOrderRepository orderRepository, IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Order.OrderItems == null || !request.Order.OrderItems.Any())
            throw new ArgumentException("Order must contain at least one item");
        
        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}",
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            CustomerName = request.Order.CustomerName,
            CustomerId = request.Order.CustomerId,
            EmployeeId = request.Order.EmployeeId,
            ShiftId = request.Order.ShiftId,
            PromotionId = request.Order.PromotionId,
            Notes = request.Order.Notes,
            TaxRate = 0.07m, // Default 7% VAT
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
        
        Money subtotal = new Money(0);
        
        foreach (var item in request.Order.OrderItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {item.ProductId} not found");
            
            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}");
            
            var unitPrice = new Money(product.Price.Amount, product.Price.Currency);
            var totalPrice = unitPrice * item.Quantity;
            subtotal = subtotal + totalPrice;
            
            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                TotalPrice = totalPrice,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            
            order.OrderItems.Add(orderItem);
            
            product.StockQuantity -= item.Quantity;
            await _productRepository.UpdateAsync(product);
        }
        
        order.Subtotal = subtotal;
        
        // Calculate tax
        var taxAmount = new Money(subtotal.Amount * order.TaxRate, subtotal.Currency);
        order.TaxAmount = taxAmount;
        
        // Calculate discount (if promotion applied)
        var discountAmount = new Money(0, subtotal.Currency);
        if (request.Order.PromotionId.HasValue)
        {
            // TODO: Apply promotion discount
            // For now, assume 0 discount
        }
        order.DiscountAmount = discountAmount;
        
        // Calculate total
        var totalAmount = subtotal + taxAmount - discountAmount;
        order.TotalAmount = totalAmount;
        
        await _orderRepository.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();
        
        return order.Id;
    }
}
