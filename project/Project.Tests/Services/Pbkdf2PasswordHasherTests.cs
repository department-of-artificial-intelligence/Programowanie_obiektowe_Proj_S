using Project.Logic.Services;
using Xunit;

namespace Project.Tests.Services
{
    public class Pbkdf2PasswordHasherTests
    {
        private readonly Pbkdf2PasswordHasher _hasher = new();

        [Fact]
        public void Hash_ShouldNotContainPlainPassword()
        {
            string hash = _hasher.Hash("StrongPassword123");

            Assert.NotEqual("StrongPassword123", hash);
            Assert.DoesNotContain("StrongPassword123", hash);
        }

        [Fact]
        public void Hash_ShouldProduceDifferentHashesForSamePassword()
        {
            Assert.NotEqual(
                _hasher.Hash("StrongPassword123"),
                _hasher.Hash("StrongPassword123"));
        }

        [Fact]
        public void Verify_ShouldReturnTrueForCorrectPassword()
        {
            string hash = _hasher.Hash("StrongPassword123");

            Assert.True(_hasher.Verify("StrongPassword123", hash));
        }

        [Fact]
        public void Verify_ShouldReturnFalseForWrongPasswordOrMalformedHash()
        {
            string hash = _hasher.Hash("StrongPassword123");

            Assert.False(_hasher.Verify("WrongPassword", hash));
            Assert.False(_hasher.Verify("StrongPassword123", "not-a-hash"));
            Assert.False(_hasher.Verify("StrongPassword123", "v1.abc.!!!.!!!"));
            Assert.False(_hasher.Verify("StrongPassword123", string.Empty));
        }

        [Fact]
        public void Hash_ShouldThrowForEmptyPassword()
        {
            Assert.Throws<ArgumentException>(() => _hasher.Hash(" "));
        }
    }
}
