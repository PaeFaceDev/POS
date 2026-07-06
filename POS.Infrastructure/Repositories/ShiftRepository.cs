using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Data;

namespace POS.Infrastructure.Repositories;

public class ShiftRepository : Repository<Shift>, IShiftRepository
{
    public ShiftRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Shift?> GetOpenShiftByEmployeeAsync(Guid employeeId)
    {
        return await _context.Shifts
            .Include(s => s.Orders)
            .FirstOrDefaultAsync(s => s.EmployeeId == employeeId && s.Status == ShiftStatus.Open);
    }
}
