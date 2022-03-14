using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public class DbContextBase : DbContext
    {
        private readonly IDbConfig _dbConfig;
        private readonly IUserContext _userContext;

        public IUserContext UserContext => _userContext;

        public DbContextBase(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public DbContextBase(IDbConfig dbConfig, IUserContext userContext)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(
                dbConfig.ConnectionString,
                opt => opt.MigrationsHistoryTable("EfMigrationHistory".ToSnakeCase()))
                  .UseSnakeCaseNamingConvention().Options)
        {
            _dbConfig = dbConfig;
            _userContext = userContext;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ConfigureNodaTime();
            modelBuilder.ConfigureObjectTypes();
            modelBuilder.ExecuteSeedInterfaces();
            modelBuilder.UseSnakeCase();
            modelBuilder.RegisterEntityConfigurations();

            base.OnModelCreating(modelBuilder);
        }

        /// <summary>
        /// Save changes async of all database entity
        /// </summary>
        /// <param name="cancellationToken">Cancellation token state</param>
        /// <returns>Returns status of savechanges result</returns>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                if (!entry.Entity.GetType().IsAssignableTo(typeof(DbEntityBase))) { continue; }

                var entity = (DbEntityBase)entry.Entity;
                if (Equals(entity, null)) continue;

                UpdateEntityBaseInfo(entity, entry.State);
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Detaches the entity from context. This should call after saving the entity to
        /// prevent the EFCore in attaching the entity to the context after processed and throws
        /// No Tracking issue. Please refer to this link https://github.com/dotnet/efcore/issues/12459
        /// </summary>
        public void DetachEntitiesFromContext()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                entry.State = EntityState.Detached;
            }
        }

        /// <summary>
        /// Updates any pending migration to database
        /// </summary>
        public void UpdateDatabaseMigration()
        {
            try
            {
                if (Database.GetPendingMigrations().Any())
                {
                    Database.Migrate();
                    Debug.WriteLine($"{GetType().Name} Successfully migrated the database.");
                }
                else
                {
                    Debug.WriteLine($"{GetType().Name} Database is up to date.");
                }

                StartDbUpMigration();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Start DbUp Migrations
        /// </summary>
        private void StartDbUpMigration()
        {
            var connectionString = _dbConfig.ConnectionString;
            var assembly = GetType().Assembly;

            DbUpMigration.Start(connectionString, assembly);
        }

        private void UpdateEntityBaseInfo<TEntity>(TEntity entity, EntityState entityState)
        {
            if (Equals(entity, null)) return;

            var dbConfigType = entity.GetType().GetInterface(nameof(IDbEntity));
            if (Equals(dbConfigType, null)) return;

            var dbEntity = (entity as IDbEntity);
            if (entityState == EntityState.Added)
            {
                // Set Log information
                dbEntity.CreatorId = UserContext.UserId;
                dbEntity.CreatedBy = UserContext.FullName;
                dbEntity.CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

                // Set authorized user information
                var authorizedUserType = entity.GetType().GetInterface(nameof(IEntityUserAuthorized));
                if (authorizedUserType != null)
                {
                    var authorizedUserEntity = (IEntityUserAuthorized)entity;
                    authorizedUserEntity.UserId = UserContext.UserId;
                }

                // Set authorized company information
                var authorizedCompanyType = entity.GetType().GetInterface(nameof(IEntityCompanyAuthorized));
                if (authorizedCompanyType != null)
                {
                    var authorizedCompanyEntity = (IEntityCompanyAuthorized)entity;
                    authorizedCompanyEntity.CompanyId = UserContext.CompanyId;
                }
            }
            else if (entityState == EntityState.Modified)
            {
                dbEntity.UpdaterId = UserContext.UserId;
                dbEntity.UpdatedBy = UserContext.FullName;
                dbEntity.UpdatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
            }
        }
    }
}
