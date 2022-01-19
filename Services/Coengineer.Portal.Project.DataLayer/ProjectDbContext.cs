using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectDbContext : DbContextBase
    {
        public DbSet<Project> Projects { get; set; }
        public DbSet<Task> Tasks { get; set; }
        //public DbSet<DurationMonth> DurationMonths { get; set; }

        public DbSet<ClientEngagement> ClientEngagements { get; set; }
        public DbSet<ClientEngagementContract> ClientEngagementContracts { get; set; }
        public DbSet<ClientEngagementPurchaseOrder> ClientEngagementPurchaseOrders { get; set; }

        //public DbSet<Budget> Budgets { get; set; }
        //public DbSet<BudgetEntry> BudgetEntries { get; set; }
        //public DbSet<BudgetEntryForecast> BudgetEntryForecasts { get; set; }

        public ProjectDbContext(DbContextOptions<DbContextBase> options)
             : base(options)
        {
        }

        public ProjectDbContext(IDbConfig dbConfig, IUserContext userContext)
            : base(dbConfig, userContext)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
