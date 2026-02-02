using FluentAssertions;
using SimpleWebApi.Domain.Authentication;
using SimpleWebApi.Infra.Models;

namespace SimpleWebApi.Domain.Tests.Authentication
{
    public class AuthenticationHelpersTests
    {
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

        [Fact]
        public void HashPassword_ShouldGenerateValidBase64Salt()
        {
            // Arrange
            var user = new User { Email = "test@example.com" };
            var password = "securePassword123";

            // Act
            user.HashPassword(password);

            // Assert
            var act = () => Convert.FromBase64String(user.Salt);
            act.Should().NotThrow();
        }

        [Fact]
        public void HashPassword_ShouldGenerateValidBase64Hash()
        {
            // Arrange
            var user = new User { Email = "test@example.com" };
            var password = "securePassword123";

            // Act
            user.HashPassword(password);

            // Assert
            var act = () => Convert.FromBase64String(user.PasswordHash);
            act.Should().NotThrow();
        }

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

        [Fact]
        public void ComputeHash_ShouldReturnDifferentHash_ForDifferentPasswords()
        {
            // Arrange
            var salt = Convert.ToBase64String(new byte[24]);
            var password1 = "password1";
            var password2 = "password2";

            // Act
            var hash1 = AuthenticationHelpers.ComputeHash(password1, salt);
            var hash2 = AuthenticationHelpers.ComputeHash(password2, salt);

            // Assert
            hash1.Should().NotBe(hash2);
        }

        [Fact]
        public void ComputeHash_ShouldReturnDifferentHash_ForDifferentSalts()
        {
            // Arrange
            var password = "samePassword";
            var salt1 = Convert.ToBase64String(new byte[24] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24 });
            var salt2 = Convert.ToBase64String(new byte[24] { 24, 23, 22, 21, 20, 19, 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 });

            // Act
            var hash1 = AuthenticationHelpers.ComputeHash(password, salt1);
            var hash2 = AuthenticationHelpers.ComputeHash(password, salt2);

            // Assert
            hash1.Should().NotBe(hash2);
        }
    }
}
