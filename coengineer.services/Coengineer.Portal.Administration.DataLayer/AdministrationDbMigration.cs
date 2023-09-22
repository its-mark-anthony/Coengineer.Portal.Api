using System;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class AdministrationDbMigration : DbUpMigrationBase, IDbMigration
    {
        private readonly ILogger<AdministrationDbMigration> _logger;
        private readonly IDbConfig _dbSettings;

        public AdministrationDbMigration(
            ILogger<AdministrationDbMigration> logger,
            IDbConfig dbSettings)
            : base(logger)
        {
            _logger = logger;
            _dbSettings = dbSettings;
        }

        public void ExecuteMigration()
        {
            try
            {
                var connectionString = _dbSettings.ConnectionString;

                // Perform creation of database if not exist
                CreateDatabaseIfNotExist(connectionString);
                PerformScriptExecution(connectionString);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                _logger.LogError($"Migration failed: {ex.Message}");
            }
        }
    }
}

