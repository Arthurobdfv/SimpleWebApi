# SimpleWebApi.Domain.Tests - Domain Layer Tests

Unit tests for the domain layer, covering services and authentication helpers.

## ?? Structure

```
SimpleWebApi.Domain.Tests/
??? Authentication/
?   ??? AuthenticationHelpersTests.cs    # Password hashing tests
??? Services/
    ??? HashServiceTests.cs              # HashService tests
    ??? UserServiceTests.cs              # UserService tests
```

## ?? Purpose

This project contains tests for:

- **Business Logic**: Testing domain rules and operations
- **Password Hashing**: Verifying security implementations
- **Service Behavior**: Testing domain service methods

## ?? Test Categories

### AuthenticationHelpersTests

Tests for the `AuthenticationHelpers` static class:

| Test | Description |
|------|-------------|
| `HashPassword_ShouldSetPasswordHashAndSalt` | Verifies hash and salt are set |
| `HashPassword_ShouldGenerateValidBase64Salt` | Salt is valid Base64 |
| `HashPassword_ShouldGenerateValidBase64Hash` | Hash is valid Base64 |
| `ComputeHash_ShouldReturnConsistentHash` | Same input = same output |
| `ComputeHash_ShouldReturnDifferentHash_ForDifferentPasswords` | Different passwords = different hashes |
| `ComputeHash_ShouldReturnDifferentHash_ForDifferentSalts` | Different salts = different hashes |

### HashServiceTests

Tests for the `HashService` class:

| Test | Description |
|------|-------------|
| Password hashing delegation | Verifies delegation to AuthenticationHelpers |

### UserServiceTests

Tests for the `UserService` class:

| Test Category | Description |
|---------------|-------------|
| GetUserByEmail | User retrieval tests |
| RegisterUser | Registration logic tests |
| UpdateUser | Update logic tests |
| Exception handling | NotFoundException, PreconditionException tests |

## ?? Test Frameworks

| Package | Purpose |
|---------|---------|
| xUnit | Test framework |
| FluentAssertions | Fluent assertion syntax |
| Moq | Mocking framework |

## ?? Running Tests

```bash
# Run all domain tests
cd SimpleWebApi.Domain.Tests
dotnet test

# Run specific test class
dotnet test --filter "FullyQualifiedName~AuthenticationHelpersTests"

# Run with verbose output
dotnet test --verbosity normal
```

## ?? Test Examples

### Testing Password Hashing

```csharp
[Fact]
public void HashPassword_ShouldSetPasswordHashAndSalt()
{
    // Arrange
    var user = new User { Email = "test@example.com" };
    var password = "securePassword123";

    // Act
    var result = user.HashPassword(password);

    // Assert
    result.PasswordHash.Should().NotBeNullOrEmpty();
    result.Salt.Should().NotBeNullOrEmpty();
    result.Should().BeSameAs(user);
}
```

### Testing Hash Consistency

```csharp
[Fact]
public void ComputeHash_ShouldReturnConsistentHash_ForSamePasswordAndSalt()
{
    // Arrange
    var password = "testPassword123";
    var salt = Convert.ToBase64String(new byte[24]);

    // Act
    var hash1 = AuthenticationHelpers.ComputeHash(password, salt);
    var hash2 = AuthenticationHelpers.ComputeHash(password, salt);

    // Assert
    hash1.Should().Be(hash2);
}
```

### Testing Business Rules

```csharp
[Fact]
public async Task RegisterUser_WithExistingEmail_ThrowsPreconditionException()
{
    // Arrange
    var userDto = new UserDto { Email = "existing@example.com" };
    _mockRepository.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                   .Returns(new List<User> { new User() });

    // Act
    Func<Task> act = async () => await _userService.RegisterUser(userDto, "password");

    // Assert
    await act.Should().ThrowAsync<PreconditionException>();
}
```

## ?? Key Testing Principles

1. **Isolation**: Domain services are tested with mocked repositories
2. **Determinism**: Salt generation tests verify properties, not specific values
3. **Security**: Hash consistency tests ensure verification will work
4. **Edge Cases**: Tests cover error conditions and boundary scenarios
