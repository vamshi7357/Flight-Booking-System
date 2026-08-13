namespace payment.DTOs
{
    public class PaymentRequestDto
    {
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
    }

    public class PaymentResponseDto
    {
        public int BookingId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public string PNR { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
