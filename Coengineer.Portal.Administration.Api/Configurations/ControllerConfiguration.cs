using Microsoft.Extensions.DependencyInjection;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;

namespace Coengineer.Portal.Administration.Api
{
    public static class ControllerConfiguration
    {
        public static IServiceCollection ConfigureControllers(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        var settings = options.JsonSerializerOptions;

                        settings.AllowTrailingCommas = false;

                        settings.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
                        settings.WithIsoDateIntervalConverter();
                        settings.WithIsoIntervalConverter();
                    });

            return services;
        }
    }
}
