using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetAllEmployeesQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<EmployeeDto>>;
public record GetEmployeeByIdQuery(Guid Id) : IRequest<EmployeeDto?>;
