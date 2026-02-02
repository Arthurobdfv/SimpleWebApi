# SimpleWebApi.Domain - Domain Layer

The domain layer contains the core business logic, domain services, and models.

## ?? Structure

```
SimpleWebApi.Domain/
??? Authentication/
?   ??? AuthenticationHelpers.cs   # Password hashing utilities
??? Mapping/
?   ??? DbModelMapping/
?       ??? DbMappingProfile.cs    # AutoMapper profile for DB models
??? Models/
?   ??? UserDto.cs                 # Domain transfer object
??? Services/
    ??? Interfaces/
    ?   ??? IHashService.cs
    ?   ??? IUserService.cs
    ??? HashService.cs             # Password hashing service
    ??? UserService.cs             # User business logic
```

## ?? Responsibilities

This layer handles:

- **Business Logic**: Core domain rules and operations
- **Domain Models**: DTOs and domain entities
- **Security Operations**: Password hashing and verification
- **Data Transformation**: Mapping between domain and infrastructure models

## ?? Services

### UserService

The `UserService` encapsulates all user-related business logic.

```csharp
public class UserService : IUserService
{
    public async Task<UserDto> GetUserByEmail(string email);
    public async Task<UserDto> RegisterUser(UserDto userToRegister, string password);
    public async Task<UserDto> UpdateUser(int id, string? email, string? password);
}
```

#### Key Features

| Operation | Description | Exceptions |
|-----------|-------------|------------|
| `GetUserByEmail` | Retrieves user by email address | `NotFoundException` if user not found |
| `RegisterUser` | Creates new user with hashed password | `PreconditionException` if email exists |
| `UpdateUser` | Updates user email and/or password | `NotFoundException` if user not found |

#### Business Rules

1. **Unique Email**: Users cannot register with an existing email
2. **Password Hashing**: Passwords are never stored in plain text
3. **Partial Updates**: Updates support changing email, password, or both

---

### HashService

The `HashService` handles password hashing operations.

```csharp
public class HashService : IHashService
{
    public void PopulateUserPasswordHash(User user, string password);
}
```

Delegates to `AuthenticationHelpers` for the actual hashing implementation.

---

### AuthenticationHelpers

Static utility class for password hashing using PBKDF2.

```csharp
public static class AuthenticationHelpers
{
    public static User HashPassword(this User user, string password);
    public static string ComputeHash(string password, string saltString);
}
```

#### Security Implementation

| Feature | Implementation |
|---------|----------------|
| **Algorithm** | PBKDF2 with SHA256 |
| **Iterations** | 10,000 |
| **Salt Size** | 24 bytes (192 bits) |
| **Hash Size** | 24 bytes (192 bits) |
| **Salt Generation** | `RandomNumberGenerator.Create()` |

#### Example Usage

```csharp
// Hashing a password
user.HashPassword("securePassword123");
// user.Salt and user.PasswordHash are now set

// Verifying a password
var computedHash = AuthenticationHelpers.ComputeHash(inputPassword, user.Salt);
var isValid = computedHash == user.PasswordHash;
```

## ?? Models

### UserDto

Domain transfer object for user data:

```csharp
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
```

**Note**: Password and hash are intentionally excluded from the DTO for security.

## ??? AutoMapper Profiles

### DbMappingProfile

Maps between domain DTOs and infrastructure models:

- `User` (Entity) ? `UserDto`

## ?? Dependencies

| Dependency | Purpose |
|------------|---------|
| `SimpleWebApi.Infra` | Repository access and entity models |
| `SimpleWebApi.Common` | Custom exceptions and enums |
| `AutoMapper` | Object mapping |

## ?? Service Registration

Registered in `DiExtensions.cs`:

```csharp
public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
{
    services.AddScoped<IUserService, UserService>();
    services.AddScoped<IHashService, HashService>();
    return services;
}
```

## ?? Security Considerations

> **Note**: This is a naive implementation for educational purposes.

### Current Implementation
- PBKDF2 with SHA256 is used (industry standard)
- Unique salt per user prevents rainbow table attacks
- 10,000 iterations provide some protection against brute force

### Recommended Improvements for Production
- Consider using Argon2id (memory-hard algorithm)
- Increase iterations based on hardware capabilities
- Implement password complexity requirements
- Add rate limiting at the authentication level
- Consider implementing password breach checking

## ?? Improvement Opportunities

- **Async Repository Calls**: Some repository calls use synchronous methods (`.FirstOrDefault()`)
- **Password Verification**: Add a dedicated method for password verification
- **Audit Logging**: Add logging for security-sensitive operations
- **Input Validation**: Add domain-level validation for email format, password strength, etc.
