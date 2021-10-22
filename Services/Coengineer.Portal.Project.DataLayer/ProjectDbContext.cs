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

        public ProjectDbContext(DbContextOptions<DbContextBase> options)
             : base(options)
        {
        }

        public ProjectDbContext(IDbConfig dbConfig)
            : base(dbConfig)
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

            base.OnModelCreating(modelBuilder);
        }
    }
}
