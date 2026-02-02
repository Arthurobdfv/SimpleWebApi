using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SimpleWebApi.Application.Services.Interfaces;
using SimpleWebApi.Controllers;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Models.UserModels;

namespace SimpleWebApi.Tests.Controllers
{
    public class UserControllerTests
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IUserApplicationService> _userApplicationServiceMock;
        private readonly UserController _sut;

        public UserControllerTests()
        {
            _mapperMock = new Mock<IMapper>();
            _userApplicationServiceMock = new Mock<IUserApplicationService>();
            _sut = new UserController(_mapperMock.Object, _userApplicationServiceMock.Object);
        }

        #region Register Tests

        [Fact]
        public async Task Register_ShouldReturnCreatedResult_WhenValidRequest()
        {
            // Arrange
            var request = new RegisterUserRequest { Email = "test@example.com", Password = "securePassword1" };
            var userDto = new UserDto { Email = request.Email };
            var createdUser = new UserDto { Id = 1, Email = request.Email };
            var response = new RegisterUserResponse { Id = 1, Email = request.Email };

            _mapperMock.Setup(x => x.Map<UserDto>(request))
                .Returns(userDto);
            _userApplicationServiceMock.Setup(x => x.RegisterUserAsync(userDto, request.Password))
                .ReturnsAsync(createdUser);
            _mapperMock.Setup(x => x.Map<RegisterUserResponse>(createdUser))
                .Returns(response);

            // Act
            var result = await _sut.Register(request);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(_sut.Register));
            var returnValue = createdResult.Value.Should().BeOfType<RegisterUserResponse>().Subject;
            returnValue.Id.Should().Be(1);
            returnValue.Email.Should().Be(request.Email);
        }

        [Fact]
        public async Task Register_ShouldReturnBadRequest_WhenModelStateIsInvalid()
        {
            // Arrange
            var request = new RegisterUserRequest { Email = "test@example.com", Password = "short" };
            _sut.ModelState.AddModelError("Password", "Password length must be between 12 and 20.");

            // Act
            var result = await _sut.Register(request);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Register_ShouldCallMapper_WithCorrectRequest()
        {
            // Arrange
            var request = new RegisterUserRequest { Email = "test@example.com", Password = "securePassword1" };
            var userDto = new UserDto { Email = request.Email };
            var createdUser = new UserDto { Id = 1, Email = request.Email };

            _mapperMock.Setup(x => x.Map<UserDto>(request))
                .Returns(userDto);
            _userApplicationServiceMock.Setup(x => x.RegisterUserAsync(userDto, request.Password))
                .ReturnsAsync(createdUser);
            _mapperMock.Setup(x => x.Map<RegisterUserResponse>(createdUser))
                .Returns(new RegisterUserResponse { Id = 1, Email = request.Email });

            // Act
            await _sut.Register(request);

            // Assert
            _mapperMock.Verify(x => x.Map<UserDto>(request), Times.Once);
            _userApplicationServiceMock.Verify(x => x.RegisterUserAsync(userDto, request.Password), Times.Once);
        }

        #endregion

        #region GetUser Tests

        [Fact]
        public async Task GetUser_ShouldReturnOkResult_WhenValidRequest()
        {
            // Arrange
            var request = new GetUserRequest { Email = "test@example.com" };
            var userDto = new UserDto { Id = 1, Email = request.Email };
            var response = new GetUserResponse { Id = 1, Email = request.Email };

            _userApplicationServiceMock.Setup(x => x.GetUserAsync(request.Email))
                .ReturnsAsync(userDto);
            _mapperMock.Setup(x => x.Map<GetUserResponse>(userDto))
                .Returns(response);

            // Act
            var result = await _sut.GetUser(request);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnValue = okResult.Value.Should().BeOfType<GetUserResponse>().Subject;
            returnValue.Id.Should().Be(1);
            returnValue.Email.Should().Be(request.Email);
        }

        [Fact]
        public async Task GetUser_ShouldReturnBadRequest_WhenModelStateIsInvalid()
        {
            // Arrange
            var request = new GetUserRequest { Email = "" };
            _sut.ModelState.AddModelError("Email", "Email is required.");

            // Act
            var result = await _sut.GetUser(request);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task GetUser_ShouldCallService_WithCorrectEmail()
        {
            // Arrange
            var request = new GetUserRequest { Email = "test@example.com" };
            var userDto = new UserDto { Id = 1, Email = request.Email };

            _userApplicationServiceMock.Setup(x => x.GetUserAsync(request.Email))
                .ReturnsAsync(userDto);
            _mapperMock.Setup(x => x.Map<GetUserResponse>(userDto))
                .Returns(new GetUserResponse { Id = 1, Email = request.Email });

            // Act
            await _sut.GetUser(request);

            // Assert
            _userApplicationServiceMock.Verify(x => x.GetUserAsync(request.Email), Times.Once);
        }

        #endregion

        #region UpdateUser Tests

        [Fact]
        public async Task UpdateUser_ShouldReturnOkResult_WhenValidRequest()
        {
            // Arrange
            var request = new UpdateUserRequest { Id = 1, Email = "updated@example.com", Password = "newPassword123!" };
            var updatedUser = new UserDto { Id = 1, Email = request.Email };
            var response = new UpdateUserResponse { Id = 1, Email = request.Email };

            _userApplicationServiceMock.Setup(x => x.UpdateUserAsync(request.Id, request.Email, request.Password))
                .ReturnsAsync(updatedUser);
            _mapperMock.Setup(x => x.Map<UpdateUserResponse>(updatedUser))
                .Returns(response);

            // Act
            var result = await _sut.UpdateUser(request);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnValue = okResult.Value.Should().BeOfType<UpdateUserResponse>().Subject;
            returnValue.Id.Should().Be(1);
            returnValue.Email.Should().Be(request.Email);
        }

        [Fact]
        public async Task UpdateUser_ShouldReturnBadRequest_WhenModelStateIsInvalid()
        {
            // Arrange
            var request = new UpdateUserRequest { Id = 0 };
            _sut.ModelState.AddModelError("Id", "Invalid user ID.");

            // Act
            var result = await _sut.UpdateUser(request);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task UpdateUser_ShouldCallService_WithCorrectParameters()
        {
            // Arrange
            var request = new UpdateUserRequest { Id = 1, Email = "updated@example.com", Password = "newPassword123!" };
            var updatedUser = new UserDto { Id = 1, Email = request.Email };

            _userApplicationServiceMock.Setup(x => x.UpdateUserAsync(request.Id, request.Email, request.Password))
                .ReturnsAsync(updatedUser);
            _mapperMock.Setup(x => x.Map<UpdateUserResponse>(updatedUser))
                .Returns(new UpdateUserResponse { Id = 1, Email = request.Email });

            // Act
            await _sut.UpdateUser(request);

            // Assert
            _userApplicationServiceMock.Verify(x => x.UpdateUserAsync(request.Id, request.Email, request.Password), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_ShouldCallService_WithNullEmailAndPassword()
        {
            // Arrange
            var request = new UpdateUserRequest { Id = 1, Email = null, Password = null };
            var updatedUser = new UserDto { Id = 1, Email = "original@example.com" };

            _userApplicationServiceMock.Setup(x => x.UpdateUserAsync(request.Id, null, null))
                .ReturnsAsync(updatedUser);
            _mapperMock.Setup(x => x.Map<UpdateUserResponse>(updatedUser))
                .Returns(new UpdateUserResponse { Id = 1, Email = "original@example.com" });

            // Act
            await _sut.UpdateUser(request);

            // Assert
            _userApplicationServiceMock.Verify(x => x.UpdateUserAsync(request.Id, null, null), Times.Once);
        }

        #endregion
    }
}
