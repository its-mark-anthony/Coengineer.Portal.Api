using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace Coengineer.Portal.User.DataLayer
{
    public class UsersDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Approver> Approvers { get; set; }
        public DbSet<ApprovalPath> ApprovalPaths { get; set; }
        public DbSet<ApprovalMapping> ApprovalMappings { get; set; }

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

            modelBuilder.ConfigureNodaTime();
            modelBuilder.UseSnakeCase();
        }
    }
}
