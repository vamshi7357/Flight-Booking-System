using check_in.DTOs;
using check_in.Repositories;
using check_in.Services;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Shared.Exceptions;

namespace checkin.Tests
{
    [TestFixture]
    public class CheckInServiceTests
    {
        private Mock<ICheckInRepository> _checkInRepoMock;
        private Mock<IPaymentClientService> _paymentClientMock;
        private Mock<IBookingClientService> _bookingClientMock;
        private Mock<ILogger<CheckInService>> _loggerMock;
        private CheckInService _checkInService;

        [SetUp]
        public void SetUp()
        {
            _checkInRepoMock = new Mock<ICheckInRepository>();
            _paymentClientMock = new Mock<IPaymentClientService>();
            _bookingClientMock = new Mock<IBookingClientService>();
            _loggerMock = new Mock<ILogger<CheckInService>>();
            _checkInService = new CheckInService(
                _checkInRepoMock.Object,
                _paymentClientMock.Object,
                _bookingClientMock.Object,
                _loggerMock.Object);
        }

        [Test]
        public async Task CheckInAsync_WhenPaymentNotFound_ThrowsNotFoundException()
        {
            var request = new CheckInRequestDto { PNR = "INVALID_PNR" };

            _paymentClientMock.Setup(p => p.GetByPnrAsync("INVALID_PNR"))
                .ReturnsAsync((PaymentDto?)null);

            var ex = Assert.ThrowsAsync<NotFoundException>(
                () => _checkInService.CheckInAsync(request));

            Assert.That(ex.Message, Is.EqualTo("No payment record found for PNR INVALID_PNR."));
        }
    }
}
