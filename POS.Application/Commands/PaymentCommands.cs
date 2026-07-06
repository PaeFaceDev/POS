using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreatePaymentCommand(CreatePaymentDto PaymentDto) : IRequest<Guid>;
