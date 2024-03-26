using Coengineer.Portal.Core.Config;
using Coengineer.Portal.PublicDates;

using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class PublicDatesConfiguration
    {
        public static IServiceCollection ConfigurePublicDates(
            this IServiceCollection services,
            IMicroserviceSecrets secretsConfig)
        {
            services.AddScoped<IPublicDatesConfig, PublicDatesConfig>(service =>
            {
                return new PublicDatesConfig()
                {
                    ApiUrl = secretsConfig.NagerDateApiUrl,
                };
            });
            services.AddHttpClient<IDateApiClient, DateApiClient>();
            services.AddScoped<IDateOperation, DateOperation>();
            return services;
        }
    }
}
