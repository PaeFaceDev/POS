using MediatR;

namespace POS.Application.Commands;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;
