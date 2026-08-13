using System.ComponentModel.DataAnnotations;

namespace search.DTOs
{
    public class AirportDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "AirportId must be a positive integer.")]
        public int AirportId { get; set; }

        [Required(ErrorMessage = "Airport name is required.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Airport name must be between 3 and 150 characters.")]
        public string AirportName { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters.")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Country must be between 2 and 100 characters.")]
        public string Country { get; set; } = string.Empty;
    }
}
