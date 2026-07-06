using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreateCustomerCommand(CreateCustomerDto CustomerDto) : IRequest<Guid>;
public record UpdateCustomerCommand(Guid Id, UpdateCustomerDto CustomerDto) : IRequest<bool>;
public record DeleteCustomerCommand(Guid Id) : IRequest<bool>;
