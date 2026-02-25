using FinGuard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinGuard.Persistence.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor: Dışarıdan gelen ayarları (Connection String vb.) alır
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Tablolarımız
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Burada Fluent API ile tablo ayarlarını yapabiliriz.
            // Şimdilik standart EF Core davranışlarına güveniyoruz.
            // İleride buraya "modelBuilder.ApplyConfigurationsFromAssembly..." ekleyeceğiz.

            base.OnModelCreating(modelBuilder);
        }
    }
}
