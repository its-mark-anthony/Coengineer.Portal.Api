using System.Reflection;
using DbUp;

namespace Coengineer.Portal.Core
{
    public class DbUpMigration
    {
        public static void Start(string connectionString, Assembly assembly)
        {
            var upgradeEngineBuilder = DeployChanges.To
                            .PostgresqlDatabase(connectionString, null)
                            .WithScriptsEmbeddedInAssembly(assembly)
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
    }
}
