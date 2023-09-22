using DbUp;
using DbUp.Helpers;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public abstract class DbUpMigrationBase
    {
        private readonly ILogger<DbUpMigrationBase> _logger;

        public DbUpMigrationBase(ILogger<DbUpMigrationBase> logger)
        {
            _logger = logger;
        }

        protected void CreateDatabaseIfNotExist(string connectionString)
        {
            EnsureDatabase.For.PostgresqlDatabase(connectionString);
        }

        protected void PerformScriptExecution(string connectionString)
        {
            _logger.LogInformation("Performing upgrade for all scripts.");

            var upgradeEngineBuilder = DeployChanges.To
                .PostgresqlDatabase(connectionString)
                .WithScriptsAndCodeEmbeddedInAssembly(GetType().Assembly, f => !f.Contains(".AlwaysRun.") && !f.Contains(".LastRun."))
                .WithTransaction()
                .LogToConsole()
                .Build();

            var result = upgradeEngineBuilder.PerformUpgrade();
            if (result.Successful)
            {
                var alwaysRunUpgrader = DeployChanges.To
                    .PostgresqlDatabase(connectionString)
                    .WithScriptsAndCodeEmbeddedInAssembly(GetType().Assembly, f => f.Contains(".AlwaysRun."))
                    .JournalTo(new NullJournal())
                    .WithTransaction()
                    .LogToConsole()
                    .Build();

                var alwaysRunResult = alwaysRunUpgrader.PerformUpgrade();

                if (alwaysRunResult.Successful)
                {
                    var lastRunUpgrader = DeployChanges.To
                        .PostgresqlDatabase(connectionString)
                        .WithScriptsAndCodeEmbeddedInAssembly(GetType().Assembly, f => f.Contains(".LastRun."))
                        .WithTransaction()
                        .LogToConsole()
                        .Build();

                    lastRunUpgrader.PerformUpgrade();
                }
            }

            _logger.LogInformation("Upgrade ended successfully.");
        }
    }
}
