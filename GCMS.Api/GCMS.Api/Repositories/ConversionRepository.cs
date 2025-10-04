using GCMS.Api.Data;
using GCMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GCMS.Api.Repositories
{
    public class ConversionRepository : IConversionRepository
    {
        private readonly GcmsDbContext _context;

        public ConversionRepository(GcmsDbContext context)
        {
            _context = context;
        }

        public async Task<List<Conversion>> GetAllAsync()
        {
            return await _context.Conversions
                .Include(c => c.FromCurrency)
                .Include(c => c.ToCurrency)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Conversion?> GetByIdAsync(int id)
        {
            return await _context.Conversions
                .Include(c => c.FromCurrency)
                .Include(c => c.ToCurrency)
                .FirstOrDefaultAsync(c => c.ConversionId == id);
        }

        public async Task<Conversion> AddAsync(Conversion conversion)
        {
            _context.Conversions.Add(conversion);
            await _context.SaveChangesAsync();
            return conversion;
        }

        public async Task<bool> UpdateAsync(Conversion conversion)
        {
            _context.Conversions.Update(conversion);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Conversions.FindAsync(id);
            if (entity == null) return false;

            _context.Conversions.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Conversions.AnyAsync(c => c.ConversionId == id);
        }
    }
}
