using MediatR;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly IOrderRepository _orderRepository;
    
    public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }
    
    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id);
        if (order == null)
            return null;
        
        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            Status = order.Status.ToString(),
            Subtotal = order.Subtotal.Amount,
            TaxAmount = order.TaxAmount.Amount,
            DiscountAmount = order.DiscountAmount.Amount,
            TotalAmount = order.TotalAmount.Amount,
            Currency = order.TotalAmount.Currency,
            TaxRate = order.TaxRate,
            CustomerId = order.CustomerId,
            CustomerName = order.CustomerName,
            EmployeeId = order.EmployeeId,
            EmployeeName = order.Employee?.FirstName + " " + order.Employee?.LastName ?? "",
            ShiftId = order.ShiftId,
            PromotionId = order.PromotionId,
            PromotionName = order.Promotion?.Name,
            Notes = order.Notes,
            OrderItems = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.ProductName,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice.Amount,
                TotalPrice = oi.TotalPrice.Amount
            }).ToList(),
            Payments = order.Payments.Select(p => new PaymentDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                Method = p.Method.ToString(),
                Amount = p.Amount,
                Change = p.Change,
                ReferenceNumber = p.ReferenceNumber,
                CardLast4Digits = p.CardLast4Digits,
                ApprovalCode = p.ApprovalCode,
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt
            }).ToList()
        };
    }
}
