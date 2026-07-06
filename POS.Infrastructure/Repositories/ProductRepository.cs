using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Data;

namespace POS.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }
    
    public async Task<Product?> GetBySkuAsync(string sku)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Sku == sku && !p.IsDeleted);
    }
    
    public async Task<Product?> GetByBarcodeAsync(string barcode)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Barcode == barcode && !p.IsDeleted);
    }
    
    public async Task<IEnumerable<Product>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        return await _dbSet
            .Where(p => p.Price.Amount >= minPrice && p.Price.Amount <= maxPrice && !p.IsDeleted)
            .ToListAsync();
    }
    
    public override async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
    }
    
    public override async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _dbSet.Where(p => !p.IsDeleted).ToListAsync();
    }
}
