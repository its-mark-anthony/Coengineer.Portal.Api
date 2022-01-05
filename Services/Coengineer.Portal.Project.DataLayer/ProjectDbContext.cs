using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectDbContext : DbContextBase
    {
        public DbSet<Project> Projects { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<ClientEngagement> ClientEngagements { get; set; }
        public DbSet<ClientEngagementContract> ClientEngagementContracts { get; set; }
        public DbSet<ClientEngagementPurchaseOrder> ClientEngagementPurchaseOrders { get; set; }
        public DbSet<ProjectBudget> ProjectBudget { get; set; }
        public DbSet<ProjectDurationMonth> ProjectDurationMonth { get; set; }
        public ProjectDbContext(DbContextOptions<DbContextBase> options)
             : base(options)
        {
        }

        public ProjectDbContext(
            IDbConfig dbConfig,
            IUserContextService userContext)
            : base(dbConfig, userContext)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>()
                .HasMany(project => project.Tasks)
                .WithOne()
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Task>()
                .HasMany(task => task.Tasks)
                .WithOne()
                .HasForeignKey(task => task.ParentTaskId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ClientEngagementPurchaseOrder>()
                .HasOne(purchaseOrder => purchaseOrder.ClientEngagement)
                .WithOne()
                .HasForeignKey<ClientEngagementPurchaseOrder>(contract => contract.ClientEngagementId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ClientEngagementContract>()
                .HasOne(contract => contract.ClientEngagement)
                .WithOne()
                .HasForeignKey<ClientEngagementContract>(contract => contract.ClientEngagementId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Project>()
                .HasMany(budget => budget.Budgets)
                .WithOne()
                .HasForeignKey(budget => budget.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Project>()
               .HasMany(duration => duration.ProjectDurationMonths)
               .WithOne()
               .HasForeignKey(duration => duration.ProjectId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectBudget>()
                .HasMany(entries => entries.BudgetEntries)
                .WithOne()
                .HasForeignKey(entries => entries.ProjectBudgetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BudgetEntries>()
                .HasMany(forecast => forecast.BudgetEntryForecast)
                .WithOne()
                .HasForeignKey(forecast => forecast.BudgetEntryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BudgetEntryForecast>()
                .HasOne(forecast => forecast.Forecast)
                .WithOne()
                .HasForeignKey<BudgetEntryForecast>(forecast => forecast.BudgetEntryId)
                .OnDelete(DeleteBehavior.NoAction);

            //modelBuilder.Entity<BudgetEntryForecast>()
            //    .HasOne(duration => duration.DurationMonth)
            //    .WithOne()
            //    .HasForeignKey<BudgetEntryForecast>(duration => duration.ProjectDurationMonthId)
            //    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProjectDurationMonth>()
                .HasOne(duration => duration.DurationMonth)
                .WithOne()
                .HasForeignKey<ProjectDurationMonth>(duration => duration.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(modelBuilder);
        }
    }
}
