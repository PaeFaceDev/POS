using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetAllShiftsQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<ShiftDto>>;
public record GetShiftByIdQuery(Guid Id) : IRequest<ShiftDto?>;
public record GetOpenShiftByEmployeeQuery(Guid EmployeeId) : IRequest<ShiftDto?>;
