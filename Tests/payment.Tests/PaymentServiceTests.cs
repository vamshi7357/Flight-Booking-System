using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using payment.DTOs;
using payment.Repositories;
using payment.Services;
using Shared.Exceptions;

namespace payment.Tests
{
    [TestFixture]
    public class PaymentServiceTests
    {
        private Mock<IPaymentRepository> _paymentRepoMock;
        private Mock<IBookingClientService> _bookingClientMock;
        private Mock<ISearchClientService> _searchClientMock;
        private Mock<IConfiguration> _configMock;
        private Mock<ILogger<PaymentService>> _loggerMock;
        private PaymentService _paymentService;

        [SetUp]
        public void SetUp()
        {
            _paymentRepoMock = new Mock<IPaymentRepository>();
            _bookingClientMock = new Mock<IBookingClientService>();
            _searchClientMock = new Mock<ISearchClientService>();
            _configMock = new Mock<IConfiguration>();
            _loggerMock = new Mock<ILogger<PaymentService>>();
            _paymentService = new PaymentService(
                _paymentRepoMock.Object,
                _bookingClientMock.Object,
                _searchClientMock.Object,
                _configMock.Object,
                _loggerMock.Object);
        }

        [Test]
        public async Task ProcessAsync_WhenBookingAlreadyConfirmed_ThrowsBusinessException()
        {
            
            var request = new PaymentRequestDto { BookingId = 1, Amount = 5000 };

            _bookingClientMock.Setup(b => b.GetBookingAsync(1))
                .ReturnsAsync(new BookingDto { BookingId = 1, BookingStatus = "CONFIRMED", TotalAmount = 5000 });

            
            var ex = Assert.ThrowsAsync<BusinessException>(
                () => _paymentService.ProcessAsync(request));

            Assert.That(ex.Message, Is.EqualTo("Payment already completed for this booking."));
        }
    }
}
