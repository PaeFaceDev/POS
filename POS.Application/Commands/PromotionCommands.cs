using MediatR;
using POS.Application.DTOs;

namespace POS.Application.Commands;

public record CreatePromotionCommand(CreatePromotionDto PromotionDto) : IRequest<Guid>;
public record UpdatePromotionCommand(Guid Id, UpdatePromotionDto PromotionDto) : IRequest<bool>;
public record DeletePromotionCommand(Guid Id) : IRequest<bool>;
