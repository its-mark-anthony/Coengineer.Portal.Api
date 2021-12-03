using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.BackgroundJob
{
    public class BackgroundJobEvent : IBackgroundJobEvent
    {
        private readonly IBackgroundJobConfig _config;

        public BackgroundJobEvent(
            IBackgroundJobConfig config)
        {
            _config = config;
        }

        public void Subscribe(IServiceCollection serviceCollection)
        {
            serviceCollection.AddHangfire(config =>
                config.UsePostgreSqlStorage(_config.ConnectionString));

            serviceCollection.AddHangfireServer();
        }

        public void Unsubscribe()
        {
            // TODO(apascual): Do the stop of hangfire event here
        }
    }
}
