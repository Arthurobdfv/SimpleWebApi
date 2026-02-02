using FluentAssertions;
using SimpleWebApi.Domain.Services;
using SimpleWebApi.Infra.Models;

namespace SimpleWebApi.Domain.Tests.Services
{
    public class HashServiceTests
    {
        private readonly HashService _sut;

        public HashServiceTests()
        {
            _sut = new HashService();
        }

        [Fact]
        public void PopulateUserPasswordHash_ShouldSetPasswordHashAndSalt()
        {
            // Arrange
            var user = new User { Email = "test@example.com" };
            var password = "securePassword123";

            // Act
            _sut.PopulateUserPasswordHash(user, password);

            // Assert
            user.PasswordHash.Should().NotBeNullOrEmpty();
            user.Salt.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void PopulateUserPasswordHash_ShouldGenerateDifferentHashesForSamePassword()
        {
            // Arrange
            var user1 = new User { Email = "test1@example.com" };
            var user2 = new User { Email = "test2@example.com" };
            var password = "samePassword123";

            // Act
            _sut.PopulateUserPasswordHash(user1, password);
            _sut.PopulateUserPasswordHash(user2, password);

            // Assert
            user1.PasswordHash.Should().NotBe(user2.PasswordHash);
            user1.Salt.Should().NotBe(user2.Salt);
        }

        [Fact]
        public void PopulateUserPasswordHash_ShouldGenerateDifferentHashesForDifferentPasswords()
        {
            // Arrange
            var user1 = new User { Email = "test@example.com" };
            var user2 = new User { Email = "test@example.com" };
            var password1 = "password123";
            var password2 = "differentPassword456";

            // Act
            _sut.PopulateUserPasswordHash(user1, password1);
            _sut.PopulateUserPasswordHash(user2, password2);

            // Assert
            user1.PasswordHash.Should().NotBe(user2.PasswordHash);
        }

        [Fact]
        public void PopulateUserPasswordHash_ShouldOverwriteExistingHashAndSalt()
        {
            // Arrange
            var user = new User
            {
                Email = "test@example.com",
                PasswordHash = "oldHash",
                Salt = "oldSalt"
            };
            var newPassword = "newPassword123";

            // Act
            _sut.PopulateUserPasswordHash(user, newPassword);

            // Assert
            user.PasswordHash.Should().NotBe("oldHash");
            user.Salt.Should().NotBe("oldSalt");
        }
    }
}
