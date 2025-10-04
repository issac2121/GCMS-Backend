using System.ComponentModel.DataAnnotations;

namespace GCMS.Api.DTOs.Conversion
{
    public class ConversionUpdateDto
    {
        [Required]
        public decimal Amount { get; set; }

        public string? Notes { get; set; }
    }
}
