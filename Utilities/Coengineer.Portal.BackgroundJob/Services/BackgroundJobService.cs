using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.BackgroundJob
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IServiceCollection _serviceCollection;
        private readonly IBackgroundJobConfig _backgroundJobConfig;

        public BackgroundJobService(
            IServiceCollection serviceCollection,
            IBackgroundJobConfig backgroundJobConfig)
        {
            _serviceCollection = serviceCollection;
            _backgroundJobConfig = backgroundJobConfig;
        }

        public void Register()
        {
            // TODO(apascual): No one is using it yet since the background job is doing its job.

            //_serviceCollection.AddHangfire(config =>
            //    config.UsePostgreSqlStorage(_backgroundJobConfig.ConnectionString));

            //_serviceCollection.AddHangfireServer();
        }
    }
}
