using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace booking.Models
{
    public class Passenger
    {
        [Key]
        public int PassengerId { get; set; }
        public int BookingId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public int Age { get; set; }
        public required string Gender { get; set; }

        [JsonIgnore]
        public Booking? Booking { get; set; }
    }
}
