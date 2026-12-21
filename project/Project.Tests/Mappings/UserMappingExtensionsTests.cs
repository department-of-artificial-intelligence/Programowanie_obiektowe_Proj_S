
using Project.DTO.Extensions;
using Project.DTO.User;
using Project.Model.Entities;
using Xunit;

namespace Project.Tests.Mappings
{
    public class UserMappingExtensionsTests
    {
        [Fact]
        public void ToDto_ShouldMapUserToUserDto()
        {

            var wallet = new Wallet();

            var user = new User(
                "Test User",
                "test@example.com",
                "password-hash",
                wallet);


            var dto = user.ToDto();


            Assert.NotNull(dto);
            Assert.Equal(user.UserId, dto.UserId);
            Assert.Equal("Test User", dto.Name);
            Assert.Equal("test@example.com", dto.Email);
        }

        [Fact]
        public void ToEntity_ShouldCreateUserWithWalletFromCreateUserDto()
        {

            var dto = new CreateUserDto
            {
                Name = "John",
                Email = "john@example.com",
                Password = "plain-password"
            };


            User user = dto.ToEntity("hashed-password");


            Assert.Equal("John", user.Name);
            Assert.Equal("john@example.com", user.Email);
            Assert.NotEqual(Guid.Empty, user.UserId);
            Assert.NotNull(user.Wallet);
            Assert.Equal(user.UserId, user.Wallet.UserId);
            Assert.Equal(0m, user.Wallet.Balance);
        }

        [Fact]
        public void ToEntity_ShouldThrowWhenPasswordHashIsEmpty()
        {
            var dto = new CreateUserDto
            {
                Name = "John",
                Email = "john@example.com",
                Password = "plain-password"
            };

            Assert.Throws<ArgumentException>(() => dto.ToEntity(string.Empty));
        }

        [Fact]
        public void UpdateFromDto_ShouldUpdateProfile()
        {

            var user = new User("John", "john@example.com", "hash", new Wallet());

            var dto = new UpdateUserDto
            {
                UserId = user.UserId,
                Name = "Johnny",
                Email = "johnny@example.com"
            };

            user.UpdateFromDto(dto);


            Assert.Equal("Johnny", user.Name);
            Assert.Equal("johnny@example.com", user.Email);
        }

        [Fact]
        public void UpdateFromDto_ShouldThrowWhenUserIdsDoNotMatch()
        {
            var user = new User("John", "john@example.com", "hash", new Wallet());

            var dto = new UpdateUserDto
            {
                UserId = Guid.NewGuid(),
                Name = "Johnny",
                Email = "johnny@example.com"
            };

            Assert.Throws<ArgumentException>(() => user.UpdateFromDto(dto));
        }
    }
}
