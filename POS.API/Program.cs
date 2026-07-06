using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using POS.Application;
using POS.Domain.Interfaces;
using POS.Infrastructure.Data;
using POS.Infrastructure.Hubs;
using POS.Infrastructure.Repositories;
using POS.Infrastructure.Services;
using Serilog;
using Serilog.Events;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "POSAPI")
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/log-.txt", 
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {Message:lj}{NewLine}{Exception}",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30)
    .CreateLogger();

try
{
    Log.Information("Starting POS API application");

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    
    // Configure Database
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Register Repositories
    builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
    builder.Services.AddScoped<IProductRepository, ProductRepository>();
    builder.Services.AddScoped<IOrderRepository, OrderRepository>();
    builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
    builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
    builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
    builder.Services.AddScoped<IShiftRepository, ShiftRepository>();
    builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
    builder.Services.AddScoped<IPromotionRepository, PromotionRepository>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    // Register Caching
    builder.Services.AddMemoryCache(options =>
    {
        options.SizeLimit = 1024; // Limit cache size to 1GB
    });

    // Register Distributed Cache (Redis) - Optional
    var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
    if (!string.IsNullOrEmpty(redisConnectionString))
    {
        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnectionString;
            options.InstanceName = "POS_";
        });
    }

    builder.Services.AddScoped<ICacheService, CacheService>();

    // Register Background Services
    builder.Services.AddHostedService<CacheWarmupService>();

    // Register MediatR
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

    // Register SignalR
    builder.Services.AddSignalR();

    // Add CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });
    
    // Add Serilog
    builder.Host.UseSerilog();
    
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("Product", new OpenApiInfo { Version = "v1", Title = "Product API" });
        c.SwaggerDoc("Order", new OpenApiInfo { Version = "v1", Title = "Order API" });
        c.SwaggerDoc("Category", new OpenApiInfo { Version = "v1", Title = "Category API" });
        c.SwaggerDoc("Customer", new OpenApiInfo { Version = "v1", Title = "Customer API" });
        c.SwaggerDoc("Employee", new OpenApiInfo { Version = "v1", Title = "Employee API" });
        c.SwaggerDoc("Shift", new OpenApiInfo { Version = "v1", Title = "Shift API" });
        c.SwaggerDoc("Payment", new OpenApiInfo { Version = "v1", Title = "Payment API" });
        c.SwaggerDoc("Promotion", new OpenApiInfo { Version = "v1", Title = "Promotion API" });
        c.DocInclusionPredicate((groupName, apiDesc) => apiDesc.GroupName == groupName);
    });
    
    var app = builder.Build();

    // Configure the HTTP request pipeline
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/Product/swagger.json", "Product API");
        c.SwaggerEndpoint("/swagger/Order/swagger.json", "Order API");
        c.SwaggerEndpoint("/swagger/Category/swagger.json", "Category API");
        c.SwaggerEndpoint("/swagger/Customer/swagger.json", "Customer API");
        c.SwaggerEndpoint("/swagger/Employee/swagger.json", "Employee API");
        c.SwaggerEndpoint("/swagger/Shift/swagger.json", "Shift API");
        c.SwaggerEndpoint("/swagger/Payment/swagger.json", "Payment API");
        c.SwaggerEndpoint("/swagger/Promotion/swagger.json", "Promotion API");
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });

    // app.UseHttpsRedirection();
    app.UseCors("AllowAll");
    app.UseAuthorization();
    
    app.MapControllers();
    app.Map("/", () => Results.Redirect("/swagger/index.html"));
    
    // Map SignalR Hubs
    app.MapHub<OrderHub>("/hubs/order");
    app.MapHub<ProductHub>("/hubs/product");

    // Ensure database is created
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<AppDbContext>();
            context.Database.EnsureCreated();
            Log.Information("Database created/verified successfully");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred creating the database");
        }
    }

    Log.Information("Application started successfully");
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
}
finally
{
    Log.CloseAndFlush();
}
