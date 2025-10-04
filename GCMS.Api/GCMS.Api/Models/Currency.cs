using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;

namespace GCMS.Api.Models
{
    public class Currency
    {
        public int CurrencyId { get; set; }

        [Required, MaxLength(3)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(5)]
        public string? Symbol { get; set; }

        [MaxLength(50)]
        public string? Country { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ExchangeRate>? BaseRates { get; set; }
        public ICollection<ExchangeRate>? TargetRates { get; set; }
        public ICollection<Conversion>? FromConversions { get; set; }
        public ICollection<Conversion>? ToConversions { get; set; }
    }
}
