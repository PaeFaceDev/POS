using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
