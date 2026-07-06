using MediatR;
using POS.Application.Common;
using POS.Application.Commands;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Handlers;

public class GetAllPromotionsQueryHandler : IRequestHandler<GetAllPromotionsQuery, PagedResult<PromotionDto>>
{
    private readonly IPromotionRepository _promotionRepository;

    public GetAllPromotionsQueryHandler(IPromotionRepository promotionRepository)
    {
        _promotionRepository = promotionRepository;
    }

    public async Task<PagedResult<PromotionDto>> Handle(GetAllPromotionsQuery request, CancellationToken cancellationToken)
    {
        var promotions = await _promotionRepository.GetAllAsync();
        var totalCount = promotions.Count();
        
        var pagedPromotions = promotions
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);
        
        var promotionDtos = pagedPromotions.Select(p => new PromotionDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Type = p.Type.ToString(),
            DiscountValue = p.DiscountValue,
            MinimumPurchase = p.MinimumPurchase,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            IsActive = p.IsActive,
            MaxUses = p.MaxUses,
            CurrentUses = p.CurrentUses,
            CreatedAt = p.CreatedAt
        });
        
        return new PagedResult<PromotionDto>
        {
            Data = promotionDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

public class GetPromotionByIdQueryHandler : IRequestHandler<GetPromotionByIdQuery, PromotionDto?>
{
    private readonly IPromotionRepository _promotionRepository;

    public GetPromotionByIdQueryHandler(IPromotionRepository promotionRepository)
    {
        _promotionRepository = promotionRepository;
    }

    public async Task<PromotionDto?> Handle(GetPromotionByIdQuery request, CancellationToken cancellationToken)
    {
        var promotion = await _promotionRepository.GetByIdAsync(request.Id);
        if (promotion == null) return null;
        
        return new PromotionDto
        {
            Id = promotion.Id,
            Name = promotion.Name,
            Description = promotion.Description,
            Type = promotion.Type.ToString(),
            DiscountValue = promotion.DiscountValue,
            MinimumPurchase = promotion.MinimumPurchase,
            StartDate = promotion.StartDate,
            EndDate = promotion.EndDate,
            IsActive = promotion.IsActive,
            MaxUses = promotion.MaxUses,
            CurrentUses = promotion.CurrentUses,
            CreatedAt = promotion.CreatedAt
        };
    }
}

public class GetActivePromotionsQueryHandler : IRequestHandler<GetActivePromotionsQuery, IEnumerable<PromotionDto>>
{
    private readonly IPromotionRepository _promotionRepository;

    public GetActivePromotionsQueryHandler(IPromotionRepository promotionRepository)
    {
        _promotionRepository = promotionRepository;
    }

    public async Task<IEnumerable<PromotionDto>> Handle(GetActivePromotionsQuery request, CancellationToken cancellationToken)
    {
        var promotions = await _promotionRepository.GetActivePromotionsAsync();
        return promotions.Select(p => new PromotionDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Type = p.Type.ToString(),
            DiscountValue = p.DiscountValue,
            MinimumPurchase = p.MinimumPurchase,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            IsActive = p.IsActive,
            MaxUses = p.MaxUses,
            CurrentUses = p.CurrentUses,
            CreatedAt = p.CreatedAt
        });
    }
}

public class GetApplicablePromotionsQueryHandler : IRequestHandler<GetApplicablePromotionsQuery, IEnumerable<PromotionDto>>
{
    private readonly IPromotionRepository _promotionRepository;

    public GetApplicablePromotionsQueryHandler(IPromotionRepository promotionRepository)
    {
        _promotionRepository = promotionRepository;
    }

    public async Task<IEnumerable<PromotionDto>> Handle(GetApplicablePromotionsQuery request, CancellationToken cancellationToken)
    {
        var promotions = await _promotionRepository.GetApplicablePromotionsAsync(request.TotalAmount);
        return promotions.Select(p => new PromotionDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Type = p.Type.ToString(),
            DiscountValue = p.DiscountValue,
            MinimumPurchase = p.MinimumPurchase,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            IsActive = p.IsActive,
            MaxUses = p.MaxUses,
            CurrentUses = p.CurrentUses,
            CreatedAt = p.CreatedAt
        });
    }
}

public class CreatePromotionCommandHandler : IRequestHandler<CreatePromotionCommand, Guid>
{
    private readonly IPromotionRepository _promotionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePromotionCommandHandler(IPromotionRepository promotionRepository, IUnitOfWork unitOfWork)
    {
        _promotionRepository = promotionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = new Promotion
        {
            Name = request.PromotionDto.Name,
            Description = request.PromotionDto.Description,
            Type = Enum.Parse<PromotionType>(request.PromotionDto.Type),
            DiscountValue = request.PromotionDto.DiscountValue,
            MinimumPurchase = request.PromotionDto.MinimumPurchase,
            StartDate = request.PromotionDto.StartDate,
            EndDate = request.PromotionDto.EndDate,
            IsActive = true,
            MaxUses = request.PromotionDto.MaxUses,
            CurrentUses = 0
        };
        
        await _promotionRepository.AddAsync(promotion);
        await _unitOfWork.SaveChangesAsync();
        
        return promotion.Id;
    }
}

public class UpdatePromotionCommandHandler : IRequestHandler<UpdatePromotionCommand, bool>
{
    private readonly IPromotionRepository _promotionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePromotionCommandHandler(IPromotionRepository promotionRepository, IUnitOfWork unitOfWork)
    {
        _promotionRepository = promotionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdatePromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = await _promotionRepository.GetByIdAsync(request.Id);
        if (promotion == null) return false;
        
        promotion.Name = request.PromotionDto.Name;
        promotion.Description = request.PromotionDto.Description;
        promotion.Type = Enum.Parse<PromotionType>(request.PromotionDto.Type);
        promotion.DiscountValue = request.PromotionDto.DiscountValue;
        promotion.MinimumPurchase = request.PromotionDto.MinimumPurchase;
        promotion.StartDate = request.PromotionDto.StartDate;
        promotion.EndDate = request.PromotionDto.EndDate;
        promotion.IsActive = request.PromotionDto.IsActive;
        promotion.MaxUses = request.PromotionDto.MaxUses;
        
        await _promotionRepository.UpdateAsync(promotion);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}

public class DeletePromotionCommandHandler : IRequestHandler<DeletePromotionCommand, bool>
{
    private readonly IPromotionRepository _promotionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePromotionCommandHandler(IPromotionRepository promotionRepository, IUnitOfWork unitOfWork)
    {
        _promotionRepository = promotionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeletePromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = await _promotionRepository.GetByIdAsync(request.Id);
        if (promotion == null) return false;
        
        await _promotionRepository.DeleteAsync(promotion);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }
}
