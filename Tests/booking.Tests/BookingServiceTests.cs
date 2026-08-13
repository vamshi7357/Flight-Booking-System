using booking.DTOs;
using booking.Repositories;
using booking.Services;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shared.Exceptions;

namespace booking.Tests
{
    [TestFixture]
    public class BookingServiceTests
    {
        private Mock<IBookingRepository> _bookingRepoMock;
        private Mock<ISearchService> _searchServiceMock;
        private Mock<ILogger<BookingService>> _loggerMock;
        private BookingService _bookingService;

        [SetUp]
        public void SetUp()
        {
            _bookingRepoMock = new Mock<IBookingRepository>();
            _searchServiceMock = new Mock<ISearchService>();
            _loggerMock = new Mock<ILogger<BookingService>>();
            _bookingService = new BookingService(_bookingRepoMock.Object, _searchServiceMock.Object, _loggerMock.Object);
        }

        [Test]
        public async Task CreateBookingAsync_WhenDuplicateBookingExists_ThrowsBusinessException()
        {
         
            var dto = new CreateBookingDto
            {
                FlightId = 1,
                Class = "Economy",
                Passengers = new List<PassengerRequestDto>
                {
                    new PassengerRequestDto { FirstName = "John", LastName = "Doe", Age = 30, Gender = "Male" }
                }
            };

            _searchServiceMock.Setup(s => s.FlightExistsAsync(dto.FlightId)).ReturnsAsync(true);
            _searchServiceMock.Setup(s => s.GetFareAsync(dto.FlightId, dto.Class))
                .ReturnsAsync(new FareDto { Price = 5000 });
            _bookingRepoMock.Setup(r => r.IsDuplicateBookingAsync(1, dto.FlightId, dto.Passengers))
                .ReturnsAsync(true);

          
            var ex = Assert.ThrowsAsync<BusinessException>(
                () => _bookingService.CreateBookingAsync(dto, userId: 1));

            Assert.That(ex.Message, Is.EqualTo("A booking with the same flight and passengers already exists."));
        }
    }
}
