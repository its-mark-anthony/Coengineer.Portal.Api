using Coengineer.Portal.Shared;
using Newtonsoft.Json;
using NodaTime;
using NodaTime.Serialization.JsonNet;

namespace Coengineer.Portal.Core
{
    public static class JsonSerializerExtension
    {
        public static string SerializeEntity<TEntity>(this TEntity entity)
        {
            var settings = GetJsonSerializerSettings();
            return JsonConvert.SerializeObject(entity, settings);
        }

        public static TEntity DeserializeEntity<TEntity>(this string jsonString)
        {
            var settings = GetJsonSerializerSettings();
            return JsonConvert.DeserializeObject<TEntity>(jsonString, settings);
        }

        static JsonSerializerSettings GetJsonSerializerSettings()
        {
            var settings = new JsonSerializerSettings();
            settings.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
            settings.ContractResolver = new ObjectPropertyContractResolver();
            settings.DateTimeZoneHandling = DateTimeZoneHandling.Unspecified;
            settings.DateParseHandling = DateParseHandling.None;
            settings.DateFormatHandling = DateFormatHandling.IsoDateFormat;
            settings.DateFormatString = ApiConstants.DefaultDateTimeFormat;

            return settings;
        }
    }
}
