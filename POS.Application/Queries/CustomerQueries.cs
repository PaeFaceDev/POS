using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetAllCustomersQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<CustomerDto>>;
public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;
public record GetCustomerByPhoneNumberQuery(string PhoneNumber) : IRequest<CustomerDto?>;
