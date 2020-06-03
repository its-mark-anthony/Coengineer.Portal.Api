using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NodaTime;
using NodaTime.Serialization.JsonNet;

namespace Coengineer.Portal.Core
{
    public static class CoreControllerConfiguration
    {
        public static IServiceCollection ConfigureCoreController(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddNewtonsoftJson(options =>
                    {
                        var settings = options.SerializerSettings;

                        settings.ContractResolver = new ObjectPropertyContractResolver();
                        settings.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
                        settings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                        settings.DateParseHandling = DateParseHandling.None;
                        settings.DateFormatHandling = DateFormatHandling.IsoDateFormat;
                        settings.DateFormatString = ApiConstants.DefaultDateTimeFormat;
                    });
            return services;
        }
    }
}
