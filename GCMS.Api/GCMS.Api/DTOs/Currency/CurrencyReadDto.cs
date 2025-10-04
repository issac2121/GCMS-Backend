namespace GCMS.Api.DTOs.Currency
{
    public class CurrencyReadDto
    {
        public int CurrencyId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Symbol { get; set; }
        public string? Country { get; set; }
        public bool IsActive { get; set; }
    }
}
