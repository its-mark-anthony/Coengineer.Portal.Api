using System.Text.Json;
using System.Text.Json.Serialization;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;

namespace Coengineer.Portal.Shared
{
    public class SerializerUtility
    {
        /// <summary>
        /// Gets the JSON Serializer options
        /// </summary>
        /// <param name="existingSettings">Existing settings to be used or extend if provided</param>
        public static JsonSerializerOptions GetJsonSerializerOptions(JsonSerializerOptions existingOptions = null)
        {
            var options = Equals(existingOptions, null) ?
                new JsonSerializerOptions() : existingOptions;

            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            //options.IgnoreNullValues = true;
            options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

            // Configure Nodatime
            options.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
            options.WithIsoDateIntervalConverter();
            options.WithIsoIntervalConverter();

            // Add object converters other than declared types
            options.Converters.Add(new ObjectConverter());
            options.Converters.Add(new ListKeyValuePairConverter());
            options.Converters.Add(new PagingConverter());
            options.Converters.Add(new DateOnlyJsonConverter());
            return options;
        }
    }
}
