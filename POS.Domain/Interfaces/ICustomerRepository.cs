using POS.Domain.Entities;

namespace POS.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByPhoneNumberAsync(string phoneNumber);
    Task<Customer?> GetByEmailAsync(string email);
}
