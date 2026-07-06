using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreateProductCommand(CreateProductDto Product) : IRequest<Guid>;
