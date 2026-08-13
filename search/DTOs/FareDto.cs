using System.ComponentModel.DataAnnotations;

namespace search.DTOs
{
    public class FareDto : IValidatableObject
    {
        [Required(ErrorMessage = "Class is required.")]
        public string Class { get; set; } = string.Empty;

        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "FlightId must be a positive integer.")]
        public int FlightId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validClasses = new[] { "Economy", "Premium Economy", "Business" };
            if (!validClasses.Contains(Class, StringComparer.OrdinalIgnoreCase))
                yield return new ValidationResult(
                    "Invalid class. Allowed values: Economy, Premium Economy, Business.",
                    new[] { nameof(Class) });
        }
    }
}
