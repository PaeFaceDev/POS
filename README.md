# POS - Point of Sale System

Full-stack POS system with Clean Architecture backend (ASP.NET Core) and modern frontend (Next.js) with real-time updates, caching, and performance optimization.

## Architecture Overview

### Backend (ASP.NET Core)

This project follows Clean Architecture principles with the following layers:

- **POS.Domain**: Core business entities, value objects, and interfaces
- **POS.Application**: Application logic, DTOs, MediatR commands/queries, and handlers
- **POS.Infrastructure**: Data access, repositories, SignalR hubs, caching services, and external services
- **POS.API**: Web API controllers, configuration, and dependency injection

### Frontend (Next.js)

Modern React-based frontend with:

- **Next.js 14**: React framework with App Router
- **TypeScript**: Type-safe development
- **TailwindCSS**: Utility-first styling
- **Zustand**: Lightweight state management
- **SignalR Client**: Real-time updates
- **Axios**: HTTP client for API calls

## Features

### Backend
- **Clean Architecture DDD**: Domain-driven design with entities, value objects, and aggregates
- **MediatR**: CQRS pattern with commands and queries
- **SignalR**: Real-time communication for orders and products
- **SOLID Principles**: Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
- **Structured Logging**: Serilog integration with console and file sinks
- **Entity Framework Core**: SQLite database (easily switchable to SQL Server)
- **Caching**: IMemoryCache with Redis support for distributed caching
- **Pagination**: Efficient data loading with pagination support
- **Background Services**: Cache warming for improved performance
- **Performance Optimization**: Async operations, caching, and efficient queries

### Frontend
- **Modern UI**: Beautiful, responsive design with TailwindCSS
- **Real-time Updates**: SignalR integration for live product/order updates
- **Shopping Cart**: Client-side cart with Zustand state management
- **Product Search**: Real-time search and filtering
- **Order Management**: View and manage orders with status tracking
- **Dark Mode**: Built-in dark mode support
- **Performance**: Optimized rendering and data fetching

## Installation Steps

### Backend Installation

#### Prerequisites

- .NET 8.0 SDK or later
- SQLite (included with .NET)
- Visual Studio 2022 or VS Code

#### Step 1: Restore NuGet Packages

```bash
dotnet restore
```

#### Step 2: Configure Connection String

Edit `POS.API/appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=POS.db"
}
```

For production with SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=POSDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=true"
}
```

#### Step 3: Configure Redis (Optional)

For distributed caching, add Redis connection string to `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=POS.db",
  "Redis": "localhost:6379"
}
```

#### Step 4: Run the Backend

```bash
cd POS.API
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

### Frontend Installation

#### Prerequisites

- Node.js 18+ or later
- npm or yarn

#### Step 1: Install Dependencies

```bash
cd POS.Frontend
npm install
```

#### Step 2: Configure Environment

Create `.env.local` file:

```env
NEXT_PUBLIC_API_URL=http://localhost:5000
```

#### Step 3: Run the Frontend

```bash
npm run dev
```

The frontend will be available at:
- `http://localhost:3000`

## API Endpoints

### Products

- `GET /api/products?page=1&pageSize=20` - Get paginated products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Orders

- `GET /api/orders?page=1&pageSize=20` - Get paginated orders
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create new order
- `PATCH /api/orders/{id}/status` - Update order status

## SignalR Hubs

### OrderHub
- Endpoint: `/hubs/order`
- Methods: `JoinOrderGroup`, `LeaveOrderGroup`, `NotifyOrderUpdate`, `BroadcastOrderUpdate`

### ProductHub
- Endpoint: `/hubs/product`
- Methods: `JoinProductGroup`, `LeaveProductGroup`, `NotifyProductUpdate`, `BroadcastProductUpdate`

## Project Structure

```
POS/
├── POS.Domain/
│   ├── Entities/
│   │   ├── BaseEntity.cs
│   │   ├── Product.cs
│   │   ├── Order.cs
│   │   └── OrderItem.cs
│   ├── ValueObjects/
│   │   ├── Price.cs
│   │   ├── Money.cs
│   │   └── OrderStatus.cs
│   └── Interfaces/
│       ├── IRepository.cs
│       ├── IUnitOfWork.cs
│       ├── IProductRepository.cs
│       └── IOrderRepository.cs
├── POS.Application/
│   ├── Common/
│   │   └── PagedResult.cs
│   ├── DTOs/
│   ├── Commands/
│   ├── Queries/
│   └── Handlers/
├── POS.Infrastructure/
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Repositories/
│   │   ├── Repository.cs
│   │   ├── ProductRepository.cs
│   │   ├── OrderRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Hubs/
│   │   ├── OrderHub.cs
│   │   └── ProductHub.cs
│   └── Services/
│       ├── CacheService.cs
│       └── CacheWarmupService.cs
├── POS.API/
│   ├── Controllers/
│   ├── Program.cs
│   └── appsettings.json
└── POS.Frontend/
    ├── src/
    │   ├── app/
    │   ├── components/
    │   ├── lib/
    │   └── store/
    ├── package.json
    └── README.md
```

## SOLID Principles Implementation

- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Open for extension, closed for modification (using interfaces)
- **Liskov Substitution**: Derived classes can substitute base classes
- **Interface Segregation**: Small, focused interfaces (IRepository, IUnitOfWork)
- **Dependency Inversion**: Depend on abstractions, not concretions (DI container)

## Logging

Logs are written to:
- Console (with colored output)
- File: `logs/log-{date}.txt` (daily rolling)

Log levels can be configured in `appsettings.json` under the `Serilog` section.

## Development

### Adding New Features

1. **Domain Layer**: Add entities and value objects in `POS.Domain`
2. **Application Layer**: Create DTOs, commands/queries, and handlers in `POS.Application`
3. **Infrastructure Layer**: Implement repositories and external services in `POS.Infrastructure`
4. **API Layer**: Add controllers and configure endpoints in `POS.API`
5. **Frontend Layer**: Add components and pages in `POS.Frontend`

### Running Tests

```bash
dotnet test
```

## Performance & Caching

### Caching Strategy

- **IMemoryCache**: Used by default for in-memory caching (1GB limit)
- **Redis**: Optional distributed caching for production deployments
- **Cache Keys**: 
  - `products:all` - All products list
  - `product:{id}` - Individual product
- **Cache Expiration**: 30 minutes default
- **Cache Warming**: Background service refreshes cache every 30 minutes

### Pagination

- Default page size: 20 items
- Maximum page size: 100 items (configurable)
- Supports large datasets efficiently

## Maintenance

### Database Maintenance

#### Backup SQLite Database

```bash
# Backup
copy POS.db POS.db.backup

# Restore
copy POS.db.backup POS.db
```

#### Clear Cache

The cache automatically expires, but you can restart the application to clear it immediately.

### Monitoring

- **Logs**: Check `logs/log-{date}.txt` for application logs
- **Performance**: Monitor cache hit rates and response times
- **Database**: Monitor SQLite file size and performance

### Scaling Considerations

#### For High Traffic

1. **Switch to SQL Server**: Update connection string in `appsettings.json`
2. **Enable Redis**: Add Redis connection string for distributed caching
3. **Load Balancing**: Deploy multiple API instances behind a load balancer
4. **CDN**: Serve static assets through CDN
5. **Database Indexing**: Add indexes for frequently queried fields

#### For Large Data Sets

1. **Increase Pagination Size**: Adjust default page size in controllers
2. **Implement Server-Side Search**: Move search logic to backend
3. **Add Database Indexing**: Create indexes on search fields
4. **Use Read Replicas**: Offload read operations to replicas

### Security Best Practices

1. **Environment Variables**: Store sensitive data in environment variables
2. **HTTPS**: Enable HTTPS in production
3. **Authentication**: Add JWT or OAuth2 authentication
4. **Rate Limiting**: Implement rate limiting for API endpoints
5. **Input Validation**: Validate all user inputs
6. **SQL Injection**: Use parameterized queries (EF Core handles this)

### Deployment

#### Backend Deployment

```bash
# Build for production
dotnet publish -c Release -o ./publish

# Run published application
cd publish
dotnet POS.API.dll
```

#### Frontend Deployment

```bash
# Build for production
npm run build

# Start production server
npm start
```

#### Docker Deployment (Optional)

Create `Dockerfile` for backend and frontend, then use `docker-compose` for orchestration.

## Troubleshooting

### Common Issues

1. **Database Connection Error**: Check connection string in `appsettings.json`
2. **Cache Not Working**: Verify Redis connection if using distributed cache
3. **SignalR Connection Failed**: Check CORS configuration and hub endpoints
4. **Frontend API Errors**: Verify `NEXT_PUBLIC_API_URL` in `.env.local`

### Debug Mode

Enable detailed logging in `appsettings.json`:

```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Debug"
  }
}
```

## License

This project is provided as-is for educational and commercial use.