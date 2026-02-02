# SimpleWebApi.Common - Shared Components

The common layer contains shared utilities, exceptions, and enumerations used across all layers.

## ?? Structure

```
SimpleWebApi.Common/
??? Enums/
?   ??? TranslationKeys.cs         # Error message keys for i18n
??? Exceptions/
    ??? ApplicationException.cs    # Base exception class
    ??? BadRequestException.cs     # 400 Bad Request
    ??? NotFoundException.cs       # 404 Not Found
    ??? PreconditionException.cs   # 412 Precondition Failed
```

## ?? Responsibilities

This layer provides:

- **Custom Exceptions**: Domain-specific exception types
- **Translation Keys**: Internationalization-ready error identifiers
- **Shared Utilities**: Common functionality used across layers

## ?? Exception Hierarchy

### Overview

```
System.Exception
??? ApplicationException (abstract)
    ??? BadRequestException
    ??? NotFoundException
    ??? PreconditionException
```

### ApplicationException (Base)

Abstract base class for all custom application exceptions:

```csharp
public abstract class ApplicationException : Exception
{
    protected ApplicationException(string message);
    protected ApplicationException(string message, Exception innerException);
    protected ApplicationException(TranslationKeys key);
    protected ApplicationException(TranslationKeys key, Exception innerException);
    protected ApplicationException(TranslationKeys key, Exception innerException, object extraInfo);
}
```

#### Features

- **Translation Key Support**: Accepts `TranslationKeys` enum for i18n-ready messages
- **Extra Info**: Supports additional context via the `Data` dictionary
- **Inner Exception**: Full support for exception chaining

---

### BadRequestException

Thrown when the client sends invalid data (HTTP 400):

```csharp
public class BadRequestException : ApplicationException
{
    public BadRequestException(string message);
    public BadRequestException(TranslationKeys key);
}
```

**Use Cases:**
- Invalid input format
- Missing required fields
- Validation failures

---

### NotFoundException

Thrown when a requested resource doesn't exist (HTTP 404):

```csharp
public class NotFoundException : ApplicationException
{
    public NotFoundException(string message);
    public NotFoundException(TranslationKeys key);
}
```

**Use Cases:**
- User not found
- Resource doesn't exist
- Invalid identifier

---

### PreconditionException

Thrown when a business precondition is not met (HTTP 412):

```csharp
public class PreconditionException : ApplicationException
{
    public PreconditionException(string message);
    public PreconditionException(TranslationKeys key);
}
```

**Use Cases:**
- User already exists (duplicate registration)
- Business rule violations
- State conflicts

## ??? Translation Keys

### TranslationKeys Enum

Provides type-safe error message identifiers:

```csharp
public enum TranslationKeys
{
    InternalServerError,
    BadRequest,
    ValidationError,
    UserAlreadyExists,
    UserNotFound,
}
```

### Purpose

1. **Internationalization**: Keys can be mapped to localized messages
2. **Consistency**: Ensures consistent error messages across the application
3. **Client Handling**: Clients can use keys to display appropriate UI messages

### HTTP Status Mapping

| Translation Key | Exception Type | HTTP Status |
|-----------------|----------------|-------------|
| `InternalServerError` | Default | 500 |
| `BadRequest` | `BadRequestException` | 400 |
| `ValidationError` | `BadRequestException` | 400 |
| `UserAlreadyExists` | `PreconditionException` | 412 |
| `UserNotFound` | `NotFoundException` | 404 |

## ?? Usage Examples

### Throwing Exceptions

```csharp
// Not found
if (user == null)
{
    throw new NotFoundException(TranslationKeys.UserNotFound);
}

// Precondition failed
if (existingUser != null)
{
    throw new PreconditionException(TranslationKeys.UserAlreadyExists);
}

// Bad request with custom message
if (string.IsNullOrEmpty(email))
{
    throw new BadRequestException("Email is required");
}
```

### Exception Handling (in API layer)

```csharp
public static ExceptionResponse Handle(Exception exception)
{
    var status = GetStatus(exception);
    
    if (exception is ApplicationException appException)
    {
        return new ExceptionResponse
        {
            StatusCode = status,
            MessageToReturn = appException.Message,  // Uses TranslationKey.ToString()
            ExceptionToLog = exception
        };
    }
    
    // Hide internal error details from client
    return new ExceptionResponse
    {
        StatusCode = status,
        MessageToReturn = "InternalServerError",
        ExceptionToLog = exception
    };
}
```

## ?? Dependencies

This project has no external dependencies, ensuring it can be referenced by all other projects without circular dependencies.

## ?? Best Practices

### When to Use Each Exception

| Scenario | Exception Type |
|----------|----------------|
| Invalid input data | `BadRequestException` |
| Resource not found | `NotFoundException` |
| Business rule violation | `PreconditionException` |
| Unexpected error | Let it bubble up (returns 500) |

### Adding New Translation Keys

1. Add the key to `TranslationKeys` enum
2. Update any localization resources (if implemented)
3. Use the key when throwing exceptions
