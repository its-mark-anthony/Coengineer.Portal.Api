using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class UsersDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<ApprovalPath> ApprovalPaths { get; set; }

        public UsersDbContext(DbContextOptions<UsersDbContext> options)
            : base(options)
        {
        }

        public UsersDbContext(IDbConfig dbConfig)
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
