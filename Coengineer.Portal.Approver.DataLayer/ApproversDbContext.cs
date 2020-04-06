using System;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class ApproversDbContext : DbContext
    {
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<ApprovalPath> ApprovalPaths { get; set; }

        public ApproversDbContext(DbContextOptions<ApproversDbContext> options)
            : base(options)
        {
        }

        public ApproversDbContext(IDbConfig dbConfig)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(dbConfig.ConnectionString).Options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var localDateConverter =
                new ValueConverter<LocalDateTime, DateTime>(v =>
                    v.ToDateTimeUnspecified(),
                    v => LocalDateTime.FromDateTime(v));

            //TODO (jedds): Initialize in base, and use attribute instead of every entity

            modelBuilder.Entity<Approver>()
                .Property(e => e.CreatedOn)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<Approver>()
                .Property(e => e.UpdatedOn)
                .HasConversion(localDateConverter);

            modelBuilder.Entity<ApprovalPath>()
                .Property(e => e.CreatedOn)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<ApprovalPath>()
                .Property(e => e.UpdatedOn)
                .HasConversion(localDateConverter);
        }
    }
}
