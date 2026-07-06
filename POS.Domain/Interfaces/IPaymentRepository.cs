using POS.Domain.Entities;

namespace POS.Domain.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<IEnumerable<Payment>> GetPaymentsByOrderIdAsync(Guid orderId);
}
