using System;
using System.Diagnostics;
using System.Linq;
using DbUp;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class MigrationService : IMigrationService
    {
        private readonly AuthDbContext _dbContext;
        private readonly IDbConnectionService _dbSettings;

        public MigrationService(
            AuthDbContext dbContext,
            IDbConnectionService dbSettings)
        {
            _dbContext = dbContext;
            _dbSettings = dbSettings;
        }

        public void StartDatabaseMigration()
        {
            try
            {
                if (this._dbContext.Database.GetPendingMigrations().Any())
                {
                    this._dbContext.Database.Migrate();
                    Debug.WriteLine("Successfully migrated the database.");
                }
                else
                {
                    Debug.WriteLine("Database is up to date.");
                }

                StartDbUpMigration();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private void StartDbUpMigration()
        {
            try
            {
                var connectionString = _dbSettings.ConnectionString;
                var upgradeEngineBuilder = DeployChanges.To
                    .PostgresqlDatabase(connectionString, null)
                    .WithScriptsEmbeddedInAssembly(GetType().Assembly)
                    .WithTransaction()
                    .LogToConsole();

                var upgrader = upgradeEngineBuilder.Build();
                if (upgrader.IsUpgradeRequired())
                {
                    var result = upgrader.PerformUpgrade();
                    if (!result.Successful)
                        throw result.Error;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }
}
