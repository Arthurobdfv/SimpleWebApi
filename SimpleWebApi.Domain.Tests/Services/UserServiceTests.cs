using AutoMapper;
using FluentAssertions;
using Moq;
using SimpleWebApi.Common.Enums;
using SimpleWebApi.Common.Exceptions;
using SimpleWebApi.Domain.Models;
using SimpleWebApi.Domain.Services;
using SimpleWebApi.Domain.Services.Interfaces;
using SimpleWebApi.Infra.Models;
using SimpleWebApi.Infra.Repositories.Interfaces;

namespace SimpleWebApi.Domain.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IRepository<User>> _userRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IHashService> _hashServiceMock;
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IRepository<User>>();
            _mapperMock = new Mock<IMapper>();
            _hashServiceMock = new Mock<IHashService>();
            _sut = new UserService(_userRepositoryMock.Object, _mapperMock.Object, _hashServiceMock.Object);
        }

        #region GetUserByEmail Tests

        [Fact]
        public async Task GetUserByEmail_ShouldReturnUser_WhenUserExists()
        {
            // Arrange
            var email = "test@example.com";
            var user = new User { Id = 1, Email = email, Name = "Test User" };
            var userDto = new UserDto { Id = 1, Email = email };

            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User> { user });
            _mapperMock.Setup(x => x.Map<UserDto>(user))
                .Returns(userDto);

            // Act
            var result = await _sut.GetUserByEmail(email);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(email);
            result.Id.Should().Be(1);
        }

        [Fact]
        public async Task GetUserByEmail_ShouldThrowNotFoundException_WhenUserDoesNotExist()
        {
            // Arrange
            var email = "nonexistent@example.com";
            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User>());

            // Act
            Func<Task> act = async () => await _sut.GetUserByEmail(email);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }

        #endregion

        #region RegisterUser Tests

        [Fact]
        public async Task RegisterUser_ShouldCreateAndReturnUser_WhenUserDoesNotExist()
        {
            // Arrange
            var userDto = new UserDto { Email = "newuser@example.com" };
            var password = "securePassword123";
            var user = new User { Email = userDto.Email };
            var createdUserDto = new UserDto { Id = 1, Email = userDto.Email };

            _mapperMock.Setup(x => x.Map<User>(userDto))
                .Returns(user);
            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User>());
            _mapperMock.Setup(x => x.Map<UserDto>(user))
                .Returns(createdUserDto);

            // Act
            var result = await _sut.RegisterUser(userDto, password);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(userDto.Email);
            _hashServiceMock.Verify(x => x.PopulateUserPasswordHash(user, password), Times.Once);
            _userRepositoryMock.Verify(x => x.InsertAsync(user), Times.Once);
            _userRepositoryMock.Verify(x => x.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task RegisterUser_ShouldThrowPreconditionException_WhenUserAlreadyExists()
        {
            // Arrange
            var userDto = new UserDto { Email = "existing@example.com" };
            var password = "securePassword123";
            var existingUser = new User { Id = 1, Email = userDto.Email };
            var user = new User { Email = userDto.Email };

            _mapperMock.Setup(x => x.Map<User>(userDto))
                .Returns(user);
            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User> { existingUser });

            // Act
            Func<Task> act = async () => await _sut.RegisterUser(userDto, password);

            // Assert
            await act.Should().ThrowAsync<PreconditionException>();
            _userRepositoryMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task RegisterUser_ShouldHashPassword_BeforeCheckingExistence()
        {
            // Arrange
            var userDto = new UserDto { Email = "newuser@example.com" };
            var password = "securePassword123";
            var user = new User { Email = userDto.Email };

            _mapperMock.Setup(x => x.Map<User>(userDto))
                .Returns(user);
            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User>());
            _mapperMock.Setup(x => x.Map<UserDto>(user))
                .Returns(new UserDto { Id = 1, Email = userDto.Email });

            // Act
            await _sut.RegisterUser(userDto, password);

            // Assert
            _hashServiceMock.Verify(x => x.PopulateUserPasswordHash(user, password), Times.Once);
        }

        #endregion

        #region UpdateUser Tests

        [Fact]
        public async Task UpdateUser_ShouldUpdateEmailAndPassword_WhenBothProvided()
        {
            // Arrange
            var userId = 1;
            var newEmail = "updated@example.com";
            var newPassword = "newPassword123!";
            var user = new User { Id = userId, Email = "old@example.com" };
            var updatedUserDto = new UserDto { Id = userId, Email = newEmail };

            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User> { user });
            _mapperMock.Setup(x => x.Map<UserDto>(user))
                .Returns(updatedUserDto);

            // Act
            var result = await _sut.UpdateUser(userId, newEmail, newPassword);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(newEmail);
            user.Email.Should().Be(newEmail);
            _hashServiceMock.Verify(x => x.PopulateUserPasswordHash(user, newPassword), Times.Once);
            _userRepositoryMock.Verify(x => x.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_ShouldUpdateOnlyEmail_WhenPasswordIsNull()
        {
            // Arrange
            var userId = 1;
            var newEmail = "updated@example.com";
            var user = new User { Id = userId, Email = "old@example.com" };
            var updatedUserDto = new UserDto { Id = userId, Email = newEmail };

            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User> { user });
            _mapperMock.Setup(x => x.Map<UserDto>(user))
                .Returns(updatedUserDto);

            // Act
            var result = await _sut.UpdateUser(userId, newEmail, null);

            // Assert
            result.Should().NotBeNull();
            user.Email.Should().Be(newEmail);
            _hashServiceMock.Verify(x => x.PopulateUserPasswordHash(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
            _userRepositoryMock.Verify(x => x.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_ShouldUpdateOnlyPassword_WhenEmailIsNull()
        {
            // Arrange
            var userId = 1;
            var originalEmail = "original@example.com";
            var newPassword = "newPassword123!";
            var user = new User { Id = userId, Email = originalEmail };
            var updatedUserDto = new UserDto { Id = userId, Email = originalEmail };

            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User> { user });
            _mapperMock.Setup(x => x.Map<UserDto>(user))
                .Returns(updatedUserDto);

            // Act
            var result = await _sut.UpdateUser(userId, null, newPassword);

            // Assert
            result.Should().NotBeNull();
            user.Email.Should().Be(originalEmail);
            _hashServiceMock.Verify(x => x.PopulateUserPasswordHash(user, newPassword), Times.Once);
            _userRepositoryMock.Verify(x => x.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_ShouldThrowNotFoundException_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = 999;
            _userRepositoryMock.Setup(x => x.Find(It.IsAny<Predicate<User>>()))
                .Returns(new List<User>());

            // Act
            Func<Task> act = async () => await _sut.UpdateUser(userId, "email@test.com", "password");

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
            _userRepositoryMock.Verify(x => x.SaveAsync(), Times.Never);
        }

        #endregion
    }
}
