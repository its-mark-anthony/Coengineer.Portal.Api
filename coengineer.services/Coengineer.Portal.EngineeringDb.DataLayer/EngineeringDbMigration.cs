using System;
using Coengineer.Portal.Core;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class EngineeringDbMigration : DbUpMigrationBase, IDbMigration
    {
        private readonly ILogger<EngineeringDbMigration> _logger;
        private readonly IDbConfig _dbSettings;

        public EngineeringDbMigration(
            ILogger<EngineeringDbMigration> logger,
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

