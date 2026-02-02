# SimpleWebApi.Application.Tests - Application Layer Tests

Unit tests for the application layer, covering application services.

## ?? Structure

```
SimpleWebApi.Application.Tests/
??? Services/
    ??? UserApplicationServiceTests.cs   # UserApplicationService tests
```

## ?? Purpose

This project contains tests for:

- **Application Services**: Testing use case orchestration
- **Service Delegation**: Verifying proper delegation to domain services
- **Error Propagation**: Testing exception handling and propagation

## ?? Test Categories

### UserApplicationServiceTests

Tests for the `UserApplicationService` class:

| Test Category | Description |
|---------------|-------------|
| GetUserAsync | User retrieval delegation tests |
| RegisterUserAsync | Registration orchestration tests |
| UpdateUserAsync | Update orchestration tests |
| Service delegation | Verifies calls to domain services |

## ?? Test Frameworks

| Package | Purpose |
|---------|---------|
| xUnit | Test framework |
| FluentAssertions | Fluent assertion syntax |
| Moq | Mocking framework |

## ?? Running Tests

```bash
# Run all application tests
cd SimpleWebApi.Application.Tests
dotnet test

# Run with verbose output
dotnet test --verbosity normal

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## ?? Test Examples

### Testing Service Delegation

```csharp
[Fact]
public async Task GetUserAsync_DelegatesToUserService()
{
    // Arrange
    var email = "test@example.com";
    var expectedUser = new UserDto { Id = 1, Email = email };
    _mockUserService.Setup(x => x.GetUserByEmail(email))
                    .ReturnsAsync(expectedUser);

    // Act
    var result = await _applicationService.GetUserAsync(email);

    // Assert
    result.Should().BeEquivalentTo(expectedUser);
    _mockUserService.Verify(x => x.GetUserByEmail(email), Times.Once);
}
```

### Testing Registration Flow

```csharp
[Fact]
public async Task RegisterUserAsync_DelegatesToUserService()
{
    // Arrange
    var userDto = new UserDto { Email = "test@example.com" };
    var password = "securePassword";
    var createdUser = new UserDto { Id = 1, Email = "test@example.com" };
    
    _mockUserService.Setup(x => x.RegisterUser(userDto, password))
                    .ReturnsAsync(createdUser);

    // Act
    var result = await _applicationService.RegisterUserAsync(userDto, password);

    // Assert
    result.Should().BeEquivalentTo(createdUser);
}
```

## ?? Key Testing Principles

1. **Mock Domain Services**: Application services are tested with mocked domain services
2. **Verify Delegation**: Tests ensure proper delegation to the correct domain methods
3. **Async Patterns**: All tests use async/await properly
4. **Single Responsibility**: Each test focuses on one behavior
