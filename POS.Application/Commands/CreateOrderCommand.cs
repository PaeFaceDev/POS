using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreateOrderCommand(CreateOrderDto Order) : IRequest<Guid>;
