using Microsoft.Data.SqlClient;
using payment.DTOs;
using payment.Models;
using payment.Repositories;
using payment.Utilities;
using Shared.Exceptions;

namespace payment.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IBookingClientService _bookingClientService;
        private readonly ISearchClientService _searchClientService;
        private readonly IConfiguration _config;
        private readonly ILogger<PaymentService> _logger;
        private static readonly Random _random = new();

        public PaymentService(IPaymentRepository paymentRepo, IBookingClientService bookingClientService, ISearchClientService searchClientService, IConfiguration config, ILogger<PaymentService> logger)
        {
            _paymentRepo = paymentRepo;
            _bookingClientService = bookingClientService;
            _searchClientService = searchClientService;
            _config = config;
            _logger = logger;
        }

        public async Task<PaymentResponseDto> ProcessAsync(PaymentRequestDto request)
        {
            _logger.LogInformation("Processing payment for BookingId {BookingId}, Amount {Amount}", request.BookingId, request.Amount);

            var booking = await _bookingClientService.GetBookingAsync(request.BookingId)
                ?? throw new NotFoundException($"Booking {request.BookingId} not found.");

            if (booking.BookingStatus == "CONFIRMED")
                throw new BusinessException("Payment already completed for this booking.");

            if (booking.BookingStatus == "FAILED")
                throw new BusinessException("Booking is in FAILED state. Cannot process payment.");

            if (request.Amount != booking.TotalAmount)
                throw new BusinessException($"Amount mismatch. Expected {booking.TotalAmount}, but received {request.Amount}.");

            var existing = await _paymentRepo.GetByBookingIdAsync(request.BookingId);
            if (existing != null)
                throw new BusinessException("Payment already completed with these details.");

            var transactionId = $"TXN{_random.Next(10000000, 99999999)}";
            var pnr = PnrGenerator.Generate();

            var payment = new Payment
            {
                BookingId = request.BookingId,
                Amount = request.Amount,
                TransactionId = transactionId,
                PNR = pnr,
                Status = "SUCCESS",
                PaymentDate = DateTime.UtcNow
            };

            await _paymentRepo.CreateAsync(payment);
            _logger.LogInformation("Payment SUCCESS — TransactionId {TransactionId}, PNR {PNR}", transactionId, pnr);

            await UpdateBookingStatusAsync(request.BookingId, "CONFIRMED");

            await _searchClientService.DecrementSeatsAsync(booking.FlightId, booking.PassengerCount > 0 ? booking.PassengerCount : 1);

            return new PaymentResponseDto
            {
                BookingId = request.BookingId,
                Status = "SUCCESS",
                TransactionId = transactionId,
                PNR = pnr,
                Message = "Payment Successful"
            };
        }

        public async Task<PaymentResponseDto?> GetByPnrAsync(string pnr)
        {
            var payment = await _paymentRepo.GetByPnrAsync(pnr);
            return payment == null ? null : MapToDto(payment, "Payment found");
        }

        public async Task<PaymentResponseDto?> GetByBookingIdAsync(int bookingId)
        {
            var payment = await _paymentRepo.GetByBookingIdAsync(bookingId);
            return payment == null ? null : MapToDto(payment, "Payment found");
        }

        public async Task<List<PaymentResponseDto>> GetAllAsync()
        {
            var payments = await _paymentRepo.GetAllAsync();
            return payments.Select(p => MapToDto(p, "Payment record")).ToList();
        }

        private async Task UpdateBookingStatusAsync(int bookingId, string status)
        {
            var connStr = _config.GetConnectionString("BookingConnectionString")!;
            await using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();
            await using var cmd = new SqlCommand(
                "UPDATE Bookings SET BookingStatus = @status WHERE BookingId = @id", conn);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", bookingId);
            await cmd.ExecuteNonQueryAsync();
            _logger.LogInformation("Booking {BookingId} status updated to {Status}", bookingId, status);
        }

        private static PaymentResponseDto MapToDto(Payment p, string message) => new()
        {
            BookingId = p.BookingId,
            Status = p.Status,
            TransactionId = p.TransactionId,
            PNR = p.PNR,
            Message = message
        };
    }
}
