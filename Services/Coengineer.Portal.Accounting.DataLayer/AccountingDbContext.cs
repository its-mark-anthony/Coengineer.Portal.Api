using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Accounting.DataLayer
{
    public class AccountingDbContext : DbContextBase
    {
        public DbSet<Procurement> Procurements { get; set; }

        public DbSet<ProcurementDetail> ProcurementDetails { get; set; }

        public DbSet<Delivery> Deliveries { get; set; }

        public DbSet<Vendor> Vendors { get; set; }

        public AccountingDbContext(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public AccountingDbContext(IDbConfig dbConfig, IUserContext userContext)
            : base(dbConfig, userContext)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
