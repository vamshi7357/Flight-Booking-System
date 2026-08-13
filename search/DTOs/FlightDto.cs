using System.ComponentModel.DataAnnotations;

namespace search.DTOs
{
    public class FlightDto
    {
        [Required(ErrorMessage = "Airline name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Airline name must be between 2 and 100 characters.")]
        public string AirLine { get; set; } = string.Empty;

        [Required(ErrorMessage = "Source city is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Source must be between 2 and 100 characters.")]
        public string Source { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination city is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Destination must be between 2 and 100 characters.")]
        public string Destination { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "AirportId must be a positive integer.")]
        public int AirportId { get; set; }

        [Required(ErrorMessage = "Date of journey is required.")]
        public DateTime DateOfJourney { get; set; }

        [Range(1, 1000, ErrorMessage = "TotalSeats must be between 1 and 1000.")]
        public int TotalSeats { get; set; }
    }
}
