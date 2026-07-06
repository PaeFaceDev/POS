using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using POS.Application.Common;
using POS.Application.DTOs;
using POS.Application.Queries;
using POS.Domain.Interfaces;

namespace POS.Infrastructure.Services;

public class CacheWarmupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CacheWarmupService> _logger;
    private readonly TimeSpan _warmupInterval = TimeSpan.FromMinutes(30);

    public CacheWarmupService(
        IServiceProvider serviceProvider,
        ILogger<CacheWarmupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Cache Warmup Service started");

        // Initial warmup
        await WarmupCacheAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_warmupInterval, stoppingToken);
                await WarmupCacheAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during cache warmup");
            }
        }

        _logger.LogInformation("Cache Warmup Service stopped");
    }

    private async Task WarmupCacheAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var cacheService = scope.ServiceProvider.GetRequiredService<ICacheService>();
        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();

        try
        {
            _logger.LogInformation("Starting cache warmup");

            // Warm up products cache
            var products = await productRepository.GetAllAsync();
            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price.Amount,
                Currency = p.Price.Currency,
                StockQuantity = p.StockQuantity,
                Sku = p.Sku,
                CreatedAt = p.CreatedAt
            }).ToList();

            await cacheService.SetAsync("products:all", productDtos, TimeSpan.FromMinutes(30), cancellationToken);
            _logger.LogInformation("Cached {Count} products", productDtos.Count);

            // Warm up individual products
            foreach (var product in products.Take(100)) // Limit to first 100 for memory efficiency
            {
                var productDto = productDtos.FirstOrDefault(p => p.Id == product.Id);
                if (productDto != null)
                {
                    await cacheService.SetAsync($"product:{product.Id}", productDto, TimeSpan.FromMinutes(30), cancellationToken);
                }
            }

            _logger.LogInformation("Cache warmup completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache warmup failed");
        }
    }
}
