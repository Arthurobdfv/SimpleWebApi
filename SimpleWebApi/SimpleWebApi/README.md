# SimpleWebApi - Web API Layer

The presentation layer of the SimpleWebApi solution, containing controllers, filters, and API models.

## ?? Structure

```
SimpleWebApi/
??? Controllers/
?   ??? UserController.cs          # User management endpoints
??? Filters/
?   ??? ExceptionHandler.cs        # Exception to response mapping
?   ??? GeneralExceptionFilter.cs  # Global exception filter
?   ??? ExceptionResponse.cs       # Response model for exceptions
??? Models/
?   ??? UserModels/
?       ??? RegisterUserRequest.cs
?       ??? RegisterUserResponse.cs
?       ??? GetUserRequest.cs
?       ??? GetUserResponse.cs
?       ??? UpdateUserRequest.cs
?       ??? UpdateUserResponse.cs
??? Mapping/
?   ??? User/
?       ??? UserProfile.cs         # AutoMapper profile for API models
??? Extensions/
?   ??? DiExtensions.cs            # Dependency injection configuration
??? Program.cs                     # Application entry point
```

## ?? Responsibilities

This layer handles:

- **HTTP Request/Response**: Managing incoming requests and outgoing responses
- **Model Binding**: Binding HTTP data to request models
- **Validation**: Model state validation before processing
- **Exception Handling**: Global exception filtering and response formatting
- **Dependency Injection**: Configuring services for the entire application

## ?? Controllers

### UserController

RESTful controller for user management operations.

| Method | Route | Description | Request Body | Response |
|--------|-------|-------------|--------------|----------|
| `POST` | `/User` | Register new user | `RegisterUserRequest` | `201 Created` with `RegisterUserResponse` |
| `GET` | `/User` | Get user by email | Query: `email` | `200 OK` with `GetUserResponse` |
| `PATCH` | `/User` | Update user | `UpdateUserRequest` | `200 OK` with `UpdateUserResponse` |

## ??? Global Exception Handling

### Overview

The exception handling system provides a clean separation between:
- **Client-facing messages**: Safe, user-friendly error messages
- **Backend logging**: Full exception details for debugging

### Components

#### `GeneralExceptionFilter`

An `ExceptionFilterAttribute` that intercepts all unhandled exceptions:

```csharp
public class GeneralExceptionFilter : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        var response = ExceptionHandler.Handle(context.Exception);
        context.Result = new ObjectResult(response.MessageToReturn)
        {
            StatusCode = (int)response.StatusCode
        };
        _logger.LogError(response.ExceptionToLog.ToString());
    }
}
```

#### `ExceptionHandler`

Maps exceptions to appropriate HTTP status codes and messages:

| Exception Type | HTTP Status Code |
|----------------|------------------|
| `BadRequestException` | 400 Bad Request |
| `NotFoundException` | 404 Not Found |
| `PreconditionException` | 412 Precondition Failed |
| `UnauthorizedAccessException` | 401 Unauthorized |
| Other exceptions | 500 Internal Server Error |

### Key Features

1. **Translation Key Support**: Uses `TranslationKeys` enum for internationalization-ready messages
2. **Information Hiding**: Internal server errors return generic messages
3. **Application Exceptions**: Custom `ApplicationException` types pass their messages to clients
4. **Detailed Logging**: Full exception details are logged while hiding them from clients

## ??? AutoMapper Profiles

### UserProfile

Maps between API request/response models and domain DTOs:

- `RegisterUserRequest` ? `UserDto`
- `UserDto` ? `RegisterUserResponse`
- `UserDto` ? `GetUserResponse`
- `UserDto` ? `UpdateUserResponse`

## ?? Dependency Injection

The `DiExtensions` class configures all services:

```csharp
services.AddServices(configuration)
    .AddInfraServices()        // Repositories, DbContext
    .AddApiMappingServices()   // AutoMapper profiles
    .AddDomainServices()       // UserService, HashService
    .AddApplicationServices(); // UserApplicationService
```

## ?? Running

```bash
cd SimpleWebApi
dotnet run
```

Default URL: `http://localhost:5013`

## ?? Request/Response Models

### RegisterUserRequest
```json
{
    "email": "user@example.com",
    "password": "securePassword123",
    "name": "John Doe"
}
```

### RegisterUserResponse
```json
{
    "id": 1,
    "email": "user@example.com",
    "name": "John Doe"
}
```

### GetUserRequest
Query parameter: `email=user@example.com`

### UpdateUserRequest
```json
{
    "id": 1,
    "email": "newemail@example.com",
    "password": "newPassword123"
}
```
