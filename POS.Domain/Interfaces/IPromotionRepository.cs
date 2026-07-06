using POS.Domain.Entities;

namespace POS.Domain.Interfaces;

public interface IPromotionRepository : IRepository<Promotion>
{
    Task<IEnumerable<Promotion>> GetActivePromotionsAsync();
    Task<IEnumerable<Promotion>> GetApplicablePromotionsAsync(decimal totalAmount);
}
