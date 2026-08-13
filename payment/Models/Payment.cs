using System.ComponentModel.DataAnnotations;

namespace payment.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public required string TransactionId { get; set; }
        public string Status { get; set; } = "SUCCESS";
        public required string PNR { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }
}
