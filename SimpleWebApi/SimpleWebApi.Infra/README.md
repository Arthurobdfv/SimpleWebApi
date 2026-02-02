# SimpleWebApi.Infra - Infrastructure Layer

The infrastructure layer handles data persistence, external services, and technical concerns.

## ?? Structure

```
SimpleWebApi.Infra/
??? Contexts/
?   ??? SimpleWebContext.cs        # Entity Framework DbContext
??? Models/
?   ??? User.cs                    # Database entity
??? Repositories/
?   ??? Interfaces/
?   ?   ??? IRepository.cs         # Generic repository interface
?   ??? RepositoryBase.cs          # Base repository implementation
?   ??? UserRepository.cs          # User-specific repository
??? ServiceRegistration/
    ??? DIExtensions.cs            # Infrastructure DI configuration
```

## ?? Responsibilities

This layer handles:

- **Data Persistence**: Entity Framework Core database operations
- **Entity Definitions**: Database entity models
- **Repository Pattern**: Abstraction over data access
- **Infrastructure Services**: External service integrations

## ??? Database Context

### SimpleWebContext

Entity Framework Core DbContext for the application:

```csharp
public class SimpleWebContext : DbContext
{
    public SimpleWebContext(DbContextOptions<SimpleWebContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
}
```

#### Current Configuration

| Setting | Value |
|---------|-------|
| Database Provider | In-Memory |
| Database Name | `SimpleWebDb` |

**Note**: In-memory database is used for simplicity. Data is not persisted between application restarts.

## ?? Entities

### User

Database entity for user data:

```csharp
public class User
{
    public int Id { get; set; }
    public string PasswordHash { get; set; }
    public string Salt { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; }
}
```

## ??? Repository Pattern

### IRepository<T>

Generic repository interface defining standard CRUD operations:

```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    IQueryable<T> GetAll();
    IEnumerable<T> Find(Predicate<T> predicate);
    Task InsertAsync(T item);
    Task DeleteAsync(int id);
    Task SaveAsync();
}
```

### RepositoryBase<T>

Abstract base class implementing common repository functionality:

```csharp
public abstract class RepositoryBase<T> : IRepository<T> where T : class
{
    protected RepositoryBase(DbContext dbContext);
    
    public async Task<T?> GetByIdAsync(int id);
    public abstract IQueryable<T> GetAll();
    public abstract IEnumerable<T> Find(Predicate<T> predicate);
    public async Task InsertAsync(T item);
    public async Task DeleteAsync(int id);
    public async Task SaveAsync();
}
```

### UserRepository

Concrete implementation for User entity operations:

```csharp
public class UserRepository : RepositoryBase<User>
{
    public UserRepository(SimpleWebContext dbContext) : base(dbContext)
    {
    }

    public override IEnumerable<User> Find(Predicate<User> predicate)
    {
        return GetAll().AsEnumerable().Where(user => predicate(user));
    }

    public override IQueryable<User> GetAll()
    {
        return Context.Set<User>();
    }
}
```

## ?? Service Registration

Infrastructure services are registered in `DIExtensions.cs`:

```csharp
public static class DIExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddDbContext<SimpleWebContext>(options => 
            options.UseInMemoryDatabase("SimpleWebDb"));
        services.AddScoped<IRepository<User>, UserRepository>();
        return services;
    }
}
```

## ?? Dependencies

| Package | Purpose |
|---------|---------|
| `Microsoft.EntityFrameworkCore` | ORM framework |
| `Microsoft.EntityFrameworkCore.InMemory` | In-memory database provider |

## ?? Improvement Opportunities

### Async Methods
The current implementation could benefit from more async operations:

```csharp
// Current (synchronous)
var user = _userRepository.Find(x => x.Email == email).FirstOrDefault();

// Improved (asynchronous)
var user = await _userRepository.FindAsync(x => x.Email == email);
```

### Transaction Support
Adding transaction support for multi-operation scenarios:

```csharp
// Recommended pattern
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    // Multiple operations
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### Real Database Provider
For production, replace in-memory database with a real provider:

```csharp
// SQL Server example
services.AddDbContext<SimpleWebContext>(options => 
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
```

### Additional Recommendations

- **Connection Resiliency**: Add retry policies for database connections
- **Query Optimization**: Use `AsNoTracking()` for read-only queries
- **Pagination**: Implement paging for `GetAll()` operations
- **Soft Delete**: Consider implementing soft delete for data retention
- **Audit Columns**: Add `CreatedAt`, `UpdatedAt`, `CreatedBy` columns
