using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Data;

namespace POS.Infrastructure.Repositories;

public class PromotionRepository : Repository<Promotion>, IPromotionRepository
{
    public PromotionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Promotion>> GetActivePromotionsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Promotions
            .Where(p => p.IsActive && 
                        p.StartDate <= now && 
                        p.EndDate >= now &&
                        (p.MaxUses == null || p.CurrentUses < p.MaxUses))
            .ToListAsync();
    }

    public async Task<IEnumerable<Promotion>> GetApplicablePromotionsAsync(decimal totalAmount)
    {
        var now = DateTime.UtcNow;
        return await _context.Promotions
            .Where(p => p.IsActive && 
                        p.StartDate <= now && 
                        p.EndDate >= now &&
                        (p.MaxUses == null || p.CurrentUses < p.MaxUses) &&
                        totalAmount >= p.MinimumPurchase)
            .ToListAsync();
    }
}
