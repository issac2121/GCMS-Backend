using System.ComponentModel.DataAnnotations;

namespace GCMS.Api.DTOs.Conversion
{
    public class ConversionCreateDto
    {
        [Required]
        public int FromCurrencyId { get; set; }

        [Required]
        public int ToCurrencyId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string? Notes { get; set; }
    }
}
