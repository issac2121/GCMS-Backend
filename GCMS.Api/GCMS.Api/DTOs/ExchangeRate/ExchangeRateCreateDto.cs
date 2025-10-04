using System.ComponentModel.DataAnnotations;

namespace GCMS.Api.DTOs.ExchangeRate
{
    public class ExchangeRateCreateDto
    {
        [Required]
        public int BaseCurrencyId { get; set; }

        [Required]
        public int TargetCurrencyId { get; set; }

        [Required]
        public decimal Rate { get; set; }

        public string? Source { get; set; }
    }
}
