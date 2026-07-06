using MediatR;
using POS.Application.Common;
using POS.Application.DTOs;

namespace POS.Application.Queries;

public record GetAllPromotionsQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<PromotionDto>>;
public record GetPromotionByIdQuery(Guid Id) : IRequest<PromotionDto?>;
public record GetActivePromotionsQuery() : IRequest<IEnumerable<PromotionDto>>;
public record GetApplicablePromotionsQuery(decimal TotalAmount) : IRequest<IEnumerable<PromotionDto>>;
