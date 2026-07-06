using POS.Domain.Entities;

namespace POS.Domain.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByUsernameAsync(string username);
}
