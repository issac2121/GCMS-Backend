using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GCMS.Api.Models
{
    public class ExchangeRate
    {
        public int ExchangeRateId { get; set; }

        [Required]
        public int BaseCurrencyId { get; set; }

        [Required]
        public int TargetCurrencyId { get; set; }

        [Required, Column(TypeName = "decimal(18,6)")]
        public decimal Rate { get; set; }

        public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string? Source { get; set; }

        public bool IsLatest { get; set; } = true;

        public Currency? BaseCurrency { get; set; }
        public Currency? TargetCurrency { get; set; }
    }
}
