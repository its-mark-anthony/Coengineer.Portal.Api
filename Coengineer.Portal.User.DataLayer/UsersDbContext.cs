using System;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace Coengineer.Portal.User.DataLayer
{
    public class UsersDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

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
            var localDateConverter =
                new ValueConverter<LocalDateTime, DateTime>(v =>
                    v.ToDateTimeUnspecified(),
                    v => LocalDateTime.FromDateTime(v));

            //TODO (jedds): Initialize in base, and use attribute instead of every entity

            modelBuilder.Entity<User>()
                .Property(e => e.CreatedOn)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<User>()
                .Property(e => e.UpdatedOn)
                .HasConversion(localDateConverter);
        }
    }
}
