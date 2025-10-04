using GCMS.Api.Data;
using GCMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GCMS.Api.Repositories
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly GcmsDbContext _context;

        public CurrencyRepository(GcmsDbContext context)
        {
            _context = context;
        }

        public async Task<List<Currency>> GetAllAsync()
        {
            return await _context.Currencies.AsNoTracking().ToListAsync();
        }

        public async Task<Currency?> GetByIdAsync(int id)
        {
            return await _context.Currencies.FindAsync(id);
        }

        public async Task<Currency> AddAsync(Currency currency)
        {
            _context.Currencies.Add(currency);
            await _context.SaveChangesAsync();
            return currency;
        }

        public async Task<bool> UpdateAsync(Currency currency)
        {
            _context.Currencies.Update(currency);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Currencies.FindAsync(id);
            if (entity == null) return false;

            _context.Currencies.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Currencies.AnyAsync(c => c.CurrencyId == id);
        }
    }
}
