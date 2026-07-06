using MediatR;
using POS.Application.Common;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class GetAllPaymentsQueryHandler : IRequestHandler<GetAllPaymentsQuery, PagedResult<PaymentDto>>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetAllPaymentsQueryHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<PagedResult<PaymentDto>> Handle(GetAllPaymentsQuery request, CancellationToken cancellationToken)
    {
        var payments = await _paymentRepository.GetAllAsync();
        var totalCount = payments.Count();
        
        var pagedPayments = payments
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);
        
        var paymentDtos = pagedPayments.Select(p => new PaymentDto
        {
            Id = p.Id,
            OrderId = p.OrderId,
            Method = p.Method.ToString(),
            Amount = p.Amount,
            Change = p.Change,
            ReferenceNumber = p.ReferenceNumber,
            CardLast4Digits = p.CardLast4Digits,
            ApprovalCode = p.ApprovalCode,
            Status = p.Status.ToString(),
            CreatedAt = p.CreatedAt
        });
        
        return new PagedResult<PaymentDto>
        {
            Data = paymentDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, PaymentDto?>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentByIdQueryHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<PaymentDto?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        var payment = await _paymentRepository.GetByIdAsync(request.Id);
        if (payment == null) return null;
        
        return new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Method = payment.Method.ToString(),
            Amount = payment.Amount,
            Change = payment.Change,
            ReferenceNumber = payment.ReferenceNumber,
            CardLast4Digits = payment.CardLast4Digits,
            ApprovalCode = payment.ApprovalCode,
            Status = payment.Status.ToString(),
            CreatedAt = payment.CreatedAt
        };
    }
}

public class GetPaymentsByOrderIdQueryHandler : IRequestHandler<GetPaymentsByOrderIdQuery, IEnumerable<PaymentDto>>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentsByOrderIdQueryHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<IEnumerable<PaymentDto>> Handle(GetPaymentsByOrderIdQuery request, CancellationToken cancellationToken)
    {
        var payments = await _paymentRepository.GetPaymentsByOrderIdAsync(request.OrderId);
        return payments.Select(p => new PaymentDto
        {
            Id = p.Id,
            OrderId = p.OrderId,
            Method = p.Method.ToString(),
            Amount = p.Amount,
            Change = p.Change,
            ReferenceNumber = p.ReferenceNumber,
            CardLast4Digits = p.CardLast4Digits,
            ApprovalCode = p.ApprovalCode,
            Status = p.Status.ToString(),
            CreatedAt = p.CreatedAt
        });
    }
}

public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, Guid>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentCommandHandler(IPaymentRepository paymentRepository, IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = new Payment
        {
            OrderId = request.PaymentDto.OrderId,
            Method = Enum.Parse<PaymentMethod>(request.PaymentDto.Method),
            Amount = request.PaymentDto.Amount,
            Change = request.PaymentDto.Change,
            ReferenceNumber = request.PaymentDto.ReferenceNumber,
            CardLast4Digits = request.PaymentDto.CardLast4Digits,
            ApprovalCode = request.PaymentDto.ApprovalCode,
            Status = PaymentStatus.Completed
        };
        
        await _paymentRepository.AddAsync(payment);
        await _unitOfWork.SaveChangesAsync();
        
        return payment.Id;
    }
}
