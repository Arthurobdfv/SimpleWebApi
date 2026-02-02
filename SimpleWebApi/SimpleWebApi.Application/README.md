# SimpleWebApi.Application - Application Layer

The application layer orchestrates business operations and serves as the bridge between the presentation and domain layers.

## ?? Structure

```
SimpleWebApi.Application/
??? Services/
?   ??? Interfaces/
?   ?   ??? IUserApplicationService.cs
?   ??? UserApplicationService.cs
```

## ?? Responsibilities

This layer handles:

- **Use Case Orchestration**: Coordinating domain services to fulfill application use cases
- **Transaction Boundaries**: Defining logical transaction scope (potential improvement area)
- **Cross-Cutting Concerns**: Application-level logging, validation, etc.

## ?? Services

### UserApplicationService

The `UserApplicationService` orchestrates user-related operations by delegating to domain services.

```csharp
public class UserApplicationService : IUserApplicationService
{
    private readonly IUserService _userService;

    public UserApplicationService(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<UserDto> GetUserAsync(string email);
    public async Task<UserDto> RegisterUserAsync(UserDto user, string password);
    public async Task<UserDto> UpdateUserAsync(int id, string? email, string? password);
}
```

### Interface: IUserApplicationService

```csharp
public interface IUserApplicationService
{
    Task<UserDto> GetUserAsync(string email);
    Task<UserDto> RegisterUserAsync(UserDto user, string password);
    Task<UserDto> UpdateUserAsync(int id, string? email, string? password);
}
```

## ?? Design Decisions

### Thin Application Layer

The application layer is intentionally thin in this implementation:

- **Simple Delegation**: Most methods directly delegate to domain services
- **Single Responsibility**: Each method handles one use case
- **Async Pattern**: All operations are asynchronous for scalability

### When to Add Logic Here

Add logic to the application layer when:

1. **Multiple Domain Services**: Operation requires coordination between multiple domain services
2. **Transaction Management**: Need to wrap multiple operations in a transaction
3. **Cross-Cutting Concerns**: Adding caching, logging, or metrics at the use case level
4. **Complex Workflows**: Multi-step business processes that don't belong in a single domain service

## ?? Dependencies

| Dependency | Purpose |
|------------|---------|
| `SimpleWebApi.Domain` | Access to domain services and DTOs |

## ?? Service Registration

Registered in `DiExtensions.cs`:

```csharp
public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
{
    services.AddScoped<IUserApplicationService, UserApplicationService>();
    return services;
}
```

## ?? Improvement Opportunities

- **Transaction Support**: Add transaction management for multi-step operations
- **Validation**: Add application-level validation before calling domain services
- **Caching**: Implement caching for frequently accessed data
- **Event Publishing**: Add domain event publishing for eventual consistency patterns
