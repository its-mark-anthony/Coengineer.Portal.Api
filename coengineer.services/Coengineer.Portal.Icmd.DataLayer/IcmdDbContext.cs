using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public class IcmdDbContext : DbContextBase
    {
        public IcmdDbContext(
            DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public IcmdDbContext(IDbConfig dbConfig, IUserContext userContext)
            : base(dbConfig, userContext)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
