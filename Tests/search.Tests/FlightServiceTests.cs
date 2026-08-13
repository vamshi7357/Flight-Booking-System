using Moq;
using NUnit.Framework;
using search.Models;
using search.Repositories;
using search.Services;
using Shared.Exceptions;

namespace search.Tests
{
    [TestFixture]
    public class FlightServiceTests
    {
        private Mock<IFlightRepository> _flightRepoMock;
        private FlightService _flightService;

        [SetUp]
        public void SetUp()
        {
            _flightRepoMock = new Mock<IFlightRepository>();
            _flightService = new FlightService(_flightRepoMock.Object);
        }

        [Test]
        public async Task DeleteFlightAsync_WhenFlightNotFound_ThrowsNotFoundException()
        {
          
            _flightRepoMock.Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Flight?)null);

      
            var ex = Assert.ThrowsAsync<NotFoundException>(
                () => _flightService.DeleteFlightAsync(99));

            Assert.That(ex.Message, Is.EqualTo("Flight with ID 99 not found."));
        }
    }
}
