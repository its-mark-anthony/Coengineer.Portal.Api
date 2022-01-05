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
        public IUserContextService UserContextService { get; private set; }

        private readonly IDbConfig _dbConfig;

        public DbContextBase(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public DbContextBase(IDbConfig dbConfig, IUserContextService userContext = default)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(
                dbConfig.ConnectionString,
                opt => opt.MigrationsHistoryTable("EfMigrationHistory".ToSnakeCase()))
                  .UseSnakeCaseNamingConvention().Options)
        {
            _dbConfig = dbConfig;
            UserContextService = userContext ?? throw new ArgumentNullException(nameof(userContext));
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

        /// <summary>
        /// Updates the entity base information
        /// </summary>
        /// <typeparam name="TEntity">Type of the entity</typeparam>
        /// <param name="entity">Target entity instance to be updated</param>
        /// <param name="entityState">Entity state of saving</param>
        private void UpdateEntityBaseInfo<TEntity>(TEntity entity, EntityState entityState)
        {
            if (Equals(entity, null)) return;

            var dbConfigType= entity.GetType().GetInterface(nameof(IDbEntity));
            if (Equals(dbConfigType, null)) return;

            var dbEntity = (entity as IDbEntity);
            if (entityState == EntityState.Added)
            {
                dbEntity.Id = dbEntity.Id == Guid.Empty ? Guid.NewGuid() : dbEntity.Id;
                dbEntity.CreatorId = UserContextService.Identity.UserId;
                dbEntity.CreatedBy = UserContextService.Identity.FullName;
                dbEntity.CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

                UpdateEntityUserAuthority(entity);
                UpdateEntityCompanyAuthority(entity);
            }
            else if (entityState == EntityState.Modified)
            {
                dbEntity.UpdaterId = UserContextService.Identity.UserId;
                dbEntity.UpdatedBy = UserContextService.Identity.FullName;
                dbEntity.UpdatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
            }
        }

        /// <summary>
        /// Updates the entity user authority
        /// </summary>
        /// <typeparam name="TEntity">Type of the entity</typeparam>
        /// <param name="entity">Target entity to apply the User information</param>
        private void UpdateEntityUserAuthority<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return;

            var authorizeUserType = entity.GetType().GetInterface(nameof(IEntityUserAuthorized));
            if (Equals(authorizeUserType, null)) return;

            (entity as IEntityUserAuthorized).UserId = UserContextService.Identity.UserId;
        }

        /// <summary>
        /// Updates the entity company authority
        /// </summary>
        /// <typeparam name="TEntity">Type of the entity</typeparam>
        /// <param name="entity">Target entity to apply the Company information</param>
        private void UpdateEntityCompanyAuthority<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return;

            var authorizeCompanyType = entity.GetType().GetInterface(nameof(IEntityCompanyAuthorized));
            if (Equals(authorizeCompanyType, null)) return;

            (entity as IEntityCompanyAuthorized).CompanyId = UserContextService.Identity.CompanyId;
        }
    }
}
