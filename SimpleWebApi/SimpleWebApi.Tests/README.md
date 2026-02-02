# SimpleWebApi.Tests - API Integration Tests

Integration tests for the Web API layer, focusing on controller behavior.

## ?? Structure

```
SimpleWebApi.Tests/
??? Controllers/
    ??? UserControllerTests.cs     # UserController integration tests
```

## ?? Purpose

This project contains tests for:

- **Controller Actions**: Testing HTTP request/response handling
- **Model Binding**: Verifying request model binding works correctly
- **Response Formatting**: Ensuring correct HTTP status codes and response bodies
- **Service Integration**: Testing controller interaction with application services

## ?? Test Categories

### UserControllerTests

Tests for the `UserController` class covering:

| Test Category | Description |
|---------------|-------------|
| Register | User registration endpoint tests |
| GetUser | User retrieval endpoint tests |
| UpdateUser | User update endpoint tests |

## ?? Test Frameworks

| Package | Purpose |
|---------|---------|
| xUnit | Test framework |
| FluentAssertions | Fluent assertion syntax |
| Moq | Mocking framework |

## ?? Running Tests

```bash
# Run all API tests
cd SimpleWebApi.Tests
dotnet test

# Run with verbose output
dotnet test --verbosity normal

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## ?? Test Patterns

### Arrange-Act-Assert

All tests follow the AAA pattern:

```csharp
[Fact]
public async Task Register_WithValidRequest_ReturnsCreatedResult()
{
    // Arrange
    var request = new RegisterUserRequest { Email = "test@example.com", Password = "password" };
    _mockService.Setup(x => x.RegisterUserAsync(It.IsAny<UserDto>(), It.IsAny<string>()))
                .ReturnsAsync(new UserDto { Id = 1, Email = "test@example.com" });

    // Act
    var result = await _controller.Register(request);

    // Assert
    result.Should().BeOfType<CreatedAtActionResult>();
}
```

### Mocking Dependencies

Controllers are tested in isolation by mocking:
- `IUserApplicationService`
- `IMapper`
