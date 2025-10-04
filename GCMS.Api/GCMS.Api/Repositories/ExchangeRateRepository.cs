using GCMS.Api.Data;
using GCMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GCMS.Api.Repositories
{
    public class ExchangeRateRepository : IExchangeRateRepository
    {
        private readonly GcmsDbContext _context;

        public ExchangeRateRepository(GcmsDbContext context)
        {
            _context = context;
        }

        public async Task<List<ExchangeRate>> GetAllAsync()
        {
            return await _context.ExchangeRates
                .Include(r => r.BaseCurrency)
                .Include(r => r.TargetCurrency)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ExchangeRate?> GetByIdAsync(int id)
        {
            return await _context.ExchangeRates
                .Include(r => r.BaseCurrency)
                .Include(r => r.TargetCurrency)
                .FirstOrDefaultAsync(r => r.ExchangeRateId == id);
        }

        public async Task<ExchangeRate> AddAsync(ExchangeRate rate)
        {
            _context.ExchangeRates.Add(rate);
            await _context.SaveChangesAsync();
            return rate;
        }

        public async Task<bool> UpdateAsync(ExchangeRate rate)
        {
            _context.ExchangeRates.Update(rate);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.ExchangeRates.FindAsync(id);
            if (entity == null) return false;

            _context.ExchangeRates.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ExchangeRates.AnyAsync(r => r.ExchangeRateId == id);
        }
    }
}
