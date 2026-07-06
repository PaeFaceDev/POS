using MediatR;
using POS.Domain.ValueObjects;

namespace POS.Application.Commands;

public record UpdateOrderStatusCommand(Guid Id, OrderStatus Status) : IRequest<bool>;
