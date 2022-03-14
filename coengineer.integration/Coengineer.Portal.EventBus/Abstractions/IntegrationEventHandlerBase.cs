using System;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.EventBus
{
    public abstract class IntegrationEventHandlerBase
    {
        protected readonly IServiceProvider ServiceProvider;

        public IntegrationEventHandlerBase(
            IServiceProvider serviceProvider)
        {
            ServiceProvider = serviceProvider;
        }

        public void AssignUserContext(string rawUserContext)
        {
            var userContext = ServiceProvider.GetRequiredService<IUserContext>();
            if (!string.IsNullOrWhiteSpace(userContext?.Email)) return;

            var jobUserContext = rawUserContext
                .DeserializeEntity<JobUserContext>();
            userContext?.Assign(jobUserContext);
        }
    }
}
