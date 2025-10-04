namespace GCMS.Api.DTOs.ExchangeRate
{
    public class ExchangeRateReadDto
    {
        public int ExchangeRateId { get; set; }
        public int BaseCurrencyId { get; set; }
        public int TargetCurrencyId { get; set; }
        public decimal Rate { get; set; }
        public DateTime RetrievedAt { get; set; }
        public string? Source { get; set; }
        public bool IsLatest { get; set; }
    }
}
