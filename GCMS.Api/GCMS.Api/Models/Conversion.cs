using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GCMS.Api.Models
{
    public class Conversion
    {
        public int ConversionId { get; set; }

        [Required]
        public int FromCurrencyId { get; set; }

        [Required]
        public int ToCurrencyId { get; set; }

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required, Column(TypeName = "decimal(18,6)")]
        public decimal RateUsed { get; set; }

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal ConvertedAmount { get; set; }

        public DateTime ConvertedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string? Notes { get; set; }

        public Currency? FromCurrency { get; set; }
        public Currency? ToCurrency { get; set; }
    }
}
