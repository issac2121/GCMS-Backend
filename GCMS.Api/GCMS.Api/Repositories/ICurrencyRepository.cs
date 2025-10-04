using GCMS.Api.Models;

namespace GCMS.Api.Repositories
{
    public interface ICurrencyRepository
    {
        Task<List<Currency>> GetAllAsync();
        Task<Currency?> GetByIdAsync(int id);
        Task<Currency> AddAsync(Currency currency);
        Task<bool> UpdateAsync(Currency currency);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
