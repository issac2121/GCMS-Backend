using System.ComponentModel.DataAnnotations;

namespace GCMS.Api.DTOs.ExchangeRate
{
    public class ExchangeRateUpdateDto
    {
        [Required]
        public decimal Rate { get; set; }

        public bool IsLatest { get; set; }
        public string? Source { get; set; }
    }
}
