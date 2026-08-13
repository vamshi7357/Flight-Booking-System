using Auth.AuthServices;
using Auth.Model;
using Auth.Repository;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace Auth.Tests
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<IUserRepository> _userRepoMock;
        private Mock<IRoleRepository> _roleRepoMock;
        private Mock<IConfiguration> _configMock;
        private AuthService _authService;

        [SetUp]
        public void SetUp()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _roleRepoMock = new Mock<IRoleRepository>();
            _configMock = new Mock<IConfiguration>();
            _authService = new AuthService(_userRepoMock.Object, _roleRepoMock.Object, _configMock.Object);
        }

        [Test]
        public async Task LoginAsync_WhenUserNotFound_ReturnsNullToken()
        {
            
            _userRepoMock.Setup(r => r.GetByUsernameOrEmailAsync("Test123@gmail.com"))
                .ReturnsAsync((User?)null);

            
            var (token, role) = await _authService.LoginAsync("Test123@gmail.com", "password123");

      
            Assert.That(token, Is.Null);
            Assert.That(role, Is.Null);
        }
    }
}
