using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetAllPaymentsQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<PaymentDto>>;
public record GetPaymentByIdQuery(Guid Id) : IRequest<PaymentDto?>;
public record GetPaymentsByOrderIdQuery(Guid OrderId) : IRequest<IEnumerable<PaymentDto>>;
