using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, PagedResult<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    
    public GetAllOrdersQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }
    
    public async Task<PagedResult<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetAllAsync();
        var totalCount = orders.Count();
        
        var pagedOrders = orders
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);
        
        var orderDtos = pagedOrders.Select(o => new OrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            OrderDate = o.OrderDate,
            Status = o.Status.ToString(),
            Subtotal = o.Subtotal.Amount,
            TaxAmount = o.TaxAmount.Amount,
            DiscountAmount = o.DiscountAmount.Amount,
            TotalAmount = o.TotalAmount.Amount,
            Currency = o.TotalAmount.Currency,
            TaxRate = o.TaxRate,
            CustomerId = o.CustomerId,
            CustomerName = o.CustomerName,
            EmployeeId = o.EmployeeId,
            EmployeeName = o.Employee?.FirstName + " " + o.Employee?.LastName ?? "",
            ShiftId = o.ShiftId,
            PromotionId = o.PromotionId,
            PromotionName = o.Promotion?.Name,
            Notes = o.Notes,
            OrderItems = o.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.ProductName,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice.Amount,
                TotalPrice = oi.TotalPrice.Amount
            }).ToList(),
            Payments = o.Payments.Select(p => new PaymentDto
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
        });
        
        return new PagedResult<OrderDto>
        {
            Data = orderDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
