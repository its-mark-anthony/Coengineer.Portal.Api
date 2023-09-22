using System.Reflection;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class AuthDbContext : IdentityDbContext<AuthUser, AuthRole, string>, IDbContext
    {
        public DbSet<Application> Applications { get; set; }
        public DbSet<AuthTenant> Tenants { get; set; }
        public DbSet<AuthCompany> Companies { get; set; }

        private readonly IUserContext _userContext;

        public AuthDbContext(DbContextOptions<AuthDbContext> options)
            : base(options)
        {
        }

        public AuthDbContext(IDbConfig dbConfig, IUserContext userContext)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(
                dbConfig.ConnectionString,
                opt => opt.MigrationsHistoryTable("EfMigrationHistory".ToSnakeCase()))
                  .UseSnakeCaseNamingConvention().Options)
        {
            _userContext = userContext;
        }

        public IUserContext UserContext => _userContext;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // TODO: Once we move this whole thing to microservice, we need to use the common for this items in core.
            // 1. Entities were already created using script: Tenant, Application, ApplicationEnvironment, and Roles.
            // 2. Use the Command and Query pattern from portal-api.
            // 3. Create a script to transfer asp_user_claims role to asp_net_roles table and asp_net_role_claims.
            // 4. Make the role dynamically obtained from Roles table during login.
            // 5. Test the whole changes and create ui updates

            // Convert naming to snake-case format
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entity.GetTableName().ToSnakeCase();
                var schema = entity.GetSchema();
                var storeObjectIdentifier = StoreObjectIdentifier.Table(tableName, schema);

                entity.SetTableName(tableName);

                foreach (var property in entity.GetProperties())
                    property.SetColumnName(property.GetColumnName(storeObjectIdentifier).ToSnakeCase());

                foreach (var key in entity.GetKeys())
                    key.SetName(key.GetName().ToSnakeCase());

                foreach (var key in entity.GetForeignKeys())
                    key.SetConstraintName(key.GetConstraintName().ToSnakeCase());

                foreach (var index in entity.GetIndexes())
                    index.SetDatabaseName(index.GetDatabaseName().ToSnakeCase());
            }

            // Register the configuration dynamically
            var assembly = Assembly.GetExecutingAssembly();
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
    }
}
