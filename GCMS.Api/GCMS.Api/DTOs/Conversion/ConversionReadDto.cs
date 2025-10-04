namespace GCMS.Api.DTOs.Conversion
{
    public class ConversionReadDto
    {
        public int ConversionId { get; set; }
        public int FromCurrencyId { get; set; }
        public int ToCurrencyId { get; set; }
        public decimal Amount { get; set; }
        public decimal RateUsed { get; set; }
        public decimal ConvertedAmount { get; set; }
        public DateTime ConvertedAt { get; set; }
        public string? Notes { get; set; }
    }
}
