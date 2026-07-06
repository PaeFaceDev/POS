using MediatR;
using POS.Application.Common;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, PagedResult<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;

    public GetAllCustomersQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<PagedResult<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetAllAsync();
        var totalCount = customers.Count();
        
        var pagedCustomers = customers
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);
        
        var customerDtos = pagedCustomers.Select(c => new CustomerDto
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            PhoneNumber = c.PhoneNumber,
            Email = c.Email,
            Address = c.Address,
            TaxId = c.TaxId,
            LoyaltyPoints = c.LoyaltyPoints,
            TotalSpent = c.TotalSpent,
            CreatedAt = c.CreatedAt
        });
        
        return new PagedResult<CustomerDto>
        {
            Data = customerDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByIdQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id);
        if (customer == null) return null;
        
        return new CustomerDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            Address = customer.Address,
            TaxId = customer.TaxId,
            LoyaltyPoints = customer.LoyaltyPoints,
            TotalSpent = customer.TotalSpent,
            CreatedAt = customer.CreatedAt
        };
    }
}

public class GetCustomerByPhoneNumberQueryHandler : IRequestHandler<GetCustomerByPhoneNumberQuery, CustomerDto?>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByPhoneNumberQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByPhoneNumberQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByPhoneNumberAsync(request.PhoneNumber);
        if (customer == null) return null;
        
        return new CustomerDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            Address = customer.Address,
            TaxId = customer.TaxId,
            LoyaltyPoints = customer.LoyaltyPoints,
            TotalSpent = customer.TotalSpent,
            CreatedAt = customer.CreatedAt
        };
    }
}

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            FirstName = request.CustomerDto.FirstName,
            LastName = request.CustomerDto.LastName,
            PhoneNumber = request.CustomerDto.PhoneNumber,
            Email = request.CustomerDto.Email,
            Address = request.CustomerDto.Address,
            TaxId = request.CustomerDto.TaxId,
            LoyaltyPoints = 0,
            TotalSpent = 0
        };
        
        await _customerRepository.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();
        
        return customer.Id;
    }
}

public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, bool>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id);
        if (customer == null) return false;
        
        customer.FirstName = request.CustomerDto.FirstName;
        customer.LastName = request.CustomerDto.LastName;
        customer.PhoneNumber = request.CustomerDto.PhoneNumber;
        customer.Email = request.CustomerDto.Email;
        customer.Address = request.CustomerDto.Address;
        customer.TaxId = request.CustomerDto.TaxId;
        
        await _customerRepository.UpdateAsync(customer);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, bool>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id);
        if (customer == null) return false;
        
        await _customerRepository.DeleteAsync(customer);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}
