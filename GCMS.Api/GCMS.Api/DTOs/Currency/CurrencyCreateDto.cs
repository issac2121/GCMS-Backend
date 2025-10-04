using System.ComponentModel.DataAnnotations;

namespace GCMS.Api.DTOs.Currency
{
    public class CurrencyCreateDto
    {
        [Required, MaxLength(3)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(5)]
        public string? Symbol { get; set; }

        [MaxLength(50)]
        public string? Country { get; set; }
    }
}
