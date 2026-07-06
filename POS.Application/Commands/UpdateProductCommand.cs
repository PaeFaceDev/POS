using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record UpdateProductCommand(Guid Id, UpdateProductDto Product) : IRequest<bool>;
