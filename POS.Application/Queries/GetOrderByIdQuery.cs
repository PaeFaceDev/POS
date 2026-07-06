using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto?>;
