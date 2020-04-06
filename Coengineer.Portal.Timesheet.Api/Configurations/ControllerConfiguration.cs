using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;

namespace Coengineer.Portal.Timesheet.Api
{
    public static class ControllerConfigurationW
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
