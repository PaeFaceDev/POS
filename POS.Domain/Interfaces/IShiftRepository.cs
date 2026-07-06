using POS.Domain.Entities;

namespace POS.Domain.Interfaces;

public interface IShiftRepository : IRepository<Shift>
{
    Task<Shift?> GetOpenShiftByEmployeeAsync(Guid employeeId);
}
