using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreateEmployeeCommand(CreateEmployeeDto EmployeeDto) : IRequest<Guid>;
public record UpdateEmployeeCommand(Guid Id, UpdateEmployeeDto EmployeeDto) : IRequest<bool>;
public record DeleteEmployeeCommand(Guid Id) : IRequest<bool>;
public record LoginCommand(LoginDto LoginDto) : IRequest<LoginResponseDto?>;
