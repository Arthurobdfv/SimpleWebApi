using FluentAssertions;
using Moq;
using SimpleWebApi.Application.Services;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Domain.Services.Interfaces;

namespace SimpleWebApi.Application.Tests.Services
{
    public class UserApplicationServiceTests
    {
        private readonly Mock<IUserService> _userServiceMock;
        private readonly UserApplicationService _sut;

        public UserApplicationServiceTests()
        {
            _userServiceMock = new Mock<IUserService>();
            _sut = new UserApplicationService(_userServiceMock.Object);
        }

        [Fact]
        public async Task GetUserAsync_ShouldReturnUser_WhenUserExists()
        {
            // Arrange
            var email = "test@example.com";
            var expectedUser = new UserDto { Id = 1, Email = email };
            _userServiceMock.Setup(x => x.GetUserByEmail(email))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _sut.GetUserAsync(email);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(email);
            result.Id.Should().Be(1);
            _userServiceMock.Verify(x => x.GetUserByEmail(email), Times.Once);
        }

        [Fact]
        public async Task RegisterUserAsync_ShouldReturnCreatedUser_WhenValidInput()
        {
            // Arrange
            var userDto = new UserDto { Email = "newuser@example.com" };
            var password = "securePassword123";
            var expectedUser = new UserDto { Id = 1, Email = userDto.Email };
            _userServiceMock.Setup(x => x.RegisterUser(userDto, password))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _sut.RegisterUserAsync(userDto, password);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(userDto.Email);
            result.Id.Should().Be(1);
            _userServiceMock.Verify(x => x.RegisterUser(userDto, password), Times.Once);
        }

        [Fact]
        public async Task UpdateUserAsync_ShouldReturnUpdatedUser_WhenValidInput()
        {
            // Arrange
            var userId = 1;
            var newEmail = "updated@example.com";
            var newPassword = "newPassword123!";
            var expectedUser = new UserDto { Id = userId, Email = newEmail };
            _userServiceMock.Setup(x => x.UpdateUser(userId, newEmail, newPassword))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _sut.UpdateUserAsync(userId, newEmail, newPassword);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(newEmail);
            result.Id.Should().Be(userId);
            _userServiceMock.Verify(x => x.UpdateUser(userId, newEmail, newPassword), Times.Once);
        }

        [Fact]
        public async Task UpdateUserAsync_ShouldCallUserService_WithNullEmail()
        {
            // Arrange
            var userId = 1;
            string? email = null;
            var password = "newPassword123!";
            var expectedUser = new UserDto { Id = userId, Email = "original@example.com" };
            _userServiceMock.Setup(x => x.UpdateUser(userId, email, password))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _sut.UpdateUserAsync(userId, email, password);

            // Assert
            result.Should().NotBeNull();
            _userServiceMock.Verify(x => x.UpdateUser(userId, email, password), Times.Once);
        }

        [Fact]
        public async Task UpdateUserAsync_ShouldCallUserService_WithNullPassword()
        {
            // Arrange
            var userId = 1;
            var email = "updated@example.com";
            string? password = null;
            var expectedUser = new UserDto { Id = userId, Email = email };
            _userServiceMock.Setup(x => x.UpdateUser(userId, email, password))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _sut.UpdateUserAsync(userId, email, password);

            // Assert
            result.Should().NotBeNull();
            _userServiceMock.Verify(x => x.UpdateUser(userId, email, password), Times.Once);
        }
    }
}
