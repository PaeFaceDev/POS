using MediatR;
using POS.Application.Common;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class GetAllEmployeesQueryHandler : IRequestHandler<GetAllEmployeesQuery, PagedResult<EmployeeDto>>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetAllEmployeesQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<EmployeeDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllAsync();
        var totalCount = employees.Count();
        
        var pagedEmployees = employees
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);
        
        var employeeDtos = pagedEmployees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Username = e.Username,
            Role = e.Role,
            PhoneNumber = e.PhoneNumber,
            IsActive = e.IsActive,
            LastLoginAt = e.LastLoginAt,
            CreatedAt = e.CreatedAt
        });
        
        return new PagedResult<EmployeeDto>
        {
            Data = employeeDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto?>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeByIdQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.Id);
        if (employee == null) return null;
        
        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Username = employee.Username,
            Role = employee.Role,
            PhoneNumber = employee.PhoneNumber,
            IsActive = employee.IsActive,
            LastLoginAt = employee.LastLoginAt,
            CreatedAt = employee.CreatedAt
        };
    }
}

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Guid>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeCommandHandler(IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        // In production, hash the password using BCrypt or similar
        var employee = new Employee
        {
            FirstName = request.EmployeeDto.FirstName,
            LastName = request.EmployeeDto.LastName,
            Username = request.EmployeeDto.Username,
            PasswordHash = request.EmployeeDto.Password, // TODO: Hash this in production
            Role = request.EmployeeDto.Role,
            PhoneNumber = request.EmployeeDto.PhoneNumber,
            IsActive = true
        };
        
        await _employeeRepository.AddAsync(employee);
        await _unitOfWork.SaveChangesAsync();
        
        return employee.Id;
    }
}

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeCommandHandler(IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.Id);
        if (employee == null) return false;
        
        employee.FirstName = request.EmployeeDto.FirstName;
        employee.LastName = request.EmployeeDto.LastName;
        employee.Role = request.EmployeeDto.Role;
        employee.PhoneNumber = request.EmployeeDto.PhoneNumber;
        employee.IsActive = request.EmployeeDto.IsActive;
        
        await _employeeRepository.UpdateAsync(employee);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}

public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEmployeeCommandHandler(IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.Id);
        if (employee == null) return false;
        
        await _employeeRepository.DeleteAsync(employee);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto?>
{
    private readonly IEmployeeRepository _employeeRepository;

    public LoginCommandHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<LoginResponseDto?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByUsernameAsync(request.LoginDto.Username);
        if (employee == null || !employee.IsActive) return null;
        
        // TODO: Verify password hash in production
        if (employee.PasswordHash != request.LoginDto.Password) return null;
        
        employee.LastLoginAt = DateTime.UtcNow;
        await _employeeRepository.UpdateAsync(employee);
        
        return new LoginResponseDto
        {
            EmployeeId = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Role = employee.Role,
            Token = Guid.NewGuid().ToString() // TODO: Generate proper JWT token
        };
    }
}
