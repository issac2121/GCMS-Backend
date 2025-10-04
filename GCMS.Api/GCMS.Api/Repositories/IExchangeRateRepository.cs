using GCMS.Api.Models;

namespace GCMS.Api.Repositories
{
    public interface IExchangeRateRepository
    {
        Task<List<ExchangeRate>> GetAllAsync();
        Task<ExchangeRate?> GetByIdAsync(int id);
        Task<ExchangeRate> AddAsync(ExchangeRate rate);
        Task<bool> UpdateAsync(ExchangeRate rate);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
