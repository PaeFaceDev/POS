using MediatR;
using POS.Application.Common;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class GetAllShiftsQueryHandler : IRequestHandler<GetAllShiftsQuery, PagedResult<ShiftDto>>
{
    private readonly IShiftRepository _shiftRepository;

    public GetAllShiftsQueryHandler(IShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public async Task<PagedResult<ShiftDto>> Handle(GetAllShiftsQuery request, CancellationToken cancellationToken)
    {
        var shifts = await _shiftRepository.GetAllAsync();
        var totalCount = shifts.Count();
        
        var pagedShifts = shifts
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);
        
        var shiftDtos = pagedShifts.Select(s => new ShiftDto
        {
            Id = s.Id,
            EmployeeId = s.EmployeeId,
            EmployeeName = s.Employee?.FirstName + " " + s.Employee?.LastName ?? "",
            OpenedAt = s.OpenedAt,
            ClosedAt = s.ClosedAt,
            OpeningCash = s.OpeningCash,
            ClosingCash = s.ClosingCash,
            CashDifference = s.CashDifference,
            Notes = s.Notes,
            Status = s.Status.ToString(),
            CreatedAt = s.CreatedAt
        });
        
        return new PagedResult<ShiftDto>
        {
            Data = shiftDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

public class GetShiftByIdQueryHandler : IRequestHandler<GetShiftByIdQuery, ShiftDto?>
{
    private readonly IShiftRepository _shiftRepository;

    public GetShiftByIdQueryHandler(IShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public async Task<ShiftDto?> Handle(GetShiftByIdQuery request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetByIdAsync(request.Id);
        if (shift == null) return null;
        
        return new ShiftDto
        {
            Id = shift.Id,
            EmployeeId = shift.EmployeeId,
            EmployeeName = shift.Employee?.FirstName + " " + shift.Employee?.LastName ?? "",
            OpenedAt = shift.OpenedAt,
            ClosedAt = shift.ClosedAt,
            OpeningCash = shift.OpeningCash,
            ClosingCash = shift.ClosingCash,
            CashDifference = shift.CashDifference,
            Notes = shift.Notes,
            Status = shift.Status.ToString(),
            CreatedAt = shift.CreatedAt
        };
    }
}

public class GetOpenShiftByEmployeeQueryHandler : IRequestHandler<GetOpenShiftByEmployeeQuery, ShiftDto?>
{
    private readonly IShiftRepository _shiftRepository;

    public GetOpenShiftByEmployeeQueryHandler(IShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public async Task<ShiftDto?> Handle(GetOpenShiftByEmployeeQuery request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetOpenShiftByEmployeeAsync(request.EmployeeId);
        if (shift == null) return null;
        
        return new ShiftDto
        {
            Id = shift.Id,
            EmployeeId = shift.EmployeeId,
            EmployeeName = shift.Employee?.FirstName + " " + shift.Employee?.LastName ?? "",
            OpenedAt = shift.OpenedAt,
            ClosedAt = shift.ClosedAt,
            OpeningCash = shift.OpeningCash,
            ClosingCash = shift.ClosingCash,
            CashDifference = shift.CashDifference,
            Notes = shift.Notes,
            Status = shift.Status.ToString(),
            CreatedAt = shift.CreatedAt
        };
    }
}

public class OpenShiftCommandHandler : IRequestHandler<OpenShiftCommand, Guid>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OpenShiftCommandHandler(IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(OpenShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = new Shift
        {
            EmployeeId = request.ShiftDto.EmployeeId,
            OpenedAt = DateTime.UtcNow,
            OpeningCash = request.ShiftDto.OpeningCash,
            ClosingCash = 0,
            CashDifference = 0,
            Status = ShiftStatus.Open
        };
        
        await _shiftRepository.AddAsync(shift);
        await _unitOfWork.SaveChangesAsync();
        
        return shift.Id;
    }
}

public class CloseShiftCommandHandler : IRequestHandler<CloseShiftCommand, bool>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CloseShiftCommandHandler(IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(CloseShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetByIdAsync(request.Id);
        if (shift == null) return false;
        
        shift.ClosedAt = DateTime.UtcNow;
        shift.ClosingCash = request.ShiftDto.ClosingCash;
        shift.CashDifference = request.ShiftDto.ClosingCash - shift.OpeningCash;
        shift.Notes = request.ShiftDto.Notes;
        shift.Status = ShiftStatus.Closed;
        
        await _shiftRepository.UpdateAsync(shift);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}
