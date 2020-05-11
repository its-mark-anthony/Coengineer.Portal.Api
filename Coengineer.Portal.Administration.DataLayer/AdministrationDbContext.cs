using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class AdministrationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<ApprovalPath> ApprovalPaths { get; set; }

        public AdministrationDbContext(DbContextOptions<AdministrationDbContext> options)
            : base(options)
        {
        }

        public AdministrationDbContext(IDbConfig dbConfig)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(dbConfig.ConnectionString).Options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Approver>()
                .HasOne(approver => approver.User)
                .WithOne()
                .HasForeignKey<Approver>(approver => approver.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approver>()
                .HasOne(approver => approver.ApprovalPath)
                .WithOne()
                .HasForeignKey<ApprovalPath>(path => path.ApproverId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.ConfigureNodaTime();
            modelBuilder.UseSnakeCase();
        }
    }
}
