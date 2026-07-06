using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreateOrderCommand(CreateOrderDto Order) : IRequest<Guid>;
public record UpdateOrderCommand(Guid Id, UpdateOrderDto Order) : IRequest<bool>;
public record DeleteOrderCommand(Guid Id) : IRequest<bool>;
public record UpdateOrderStatusCommand(Guid Id, string Status) : IRequest<bool>;
