using GCMS.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace GCMS.Api.Data
{
    public class GcmsDbContext : DbContext
    {
        public GcmsDbContext(DbContextOptions<GcmsDbContext> options) : base(options) { }

        public DbSet<Currency> Currencies => Set<Currency>();
        public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
        public DbSet<Conversion> Conversions => Set<Conversion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Currency>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<ExchangeRate>()
                .HasOne(er => er.BaseCurrency)
                .WithMany(c => c.BaseRates!)
                .HasForeignKey(er => er.BaseCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRate>()
                .HasOne(er => er.TargetCurrency)
                .WithMany(c => c.TargetRates!)
                .HasForeignKey(er => er.TargetCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversion>()
                .HasOne(c => c.FromCurrency)
                .WithMany(cu => cu.FromConversions!)
                .HasForeignKey(c => c.FromCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversion>()
                .HasOne(c => c.ToCurrency)
                .WithMany(cu => cu.ToConversions!)
                .HasForeignKey(c => c.ToCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
