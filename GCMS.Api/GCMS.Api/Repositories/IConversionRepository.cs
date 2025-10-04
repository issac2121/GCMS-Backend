using GCMS.Api.Models;

namespace GCMS.Api.Repositories
{
    public interface IConversionRepository
    {
        Task<List<Conversion>> GetAllAsync();
        Task<Conversion?> GetByIdAsync(int id);
        Task<Conversion> AddAsync(Conversion conversion);
        Task<bool> UpdateAsync(Conversion conversion);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
