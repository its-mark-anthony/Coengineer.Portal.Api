using Coengineer.Portal.Shared;
using Newtonsoft.Json;
using NodaTime;
using NodaTime.Serialization.JsonNet;

namespace Coengineer.Portal.Core
{
    public class SerializerUtility
    {
        /// <summary>
        /// Gets the JSON Serializer Settings
        /// </summary>
        /// <param name="existingSettings">Existing settings to be used or extend if provided</param>
        public static JsonSerializerSettings GetJsonSerializerSettings(JsonSerializerSettings existingSettings = null)
        {
            var settings = Equals(existingSettings, null) ?
                new JsonSerializerSettings() : existingSettings;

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
