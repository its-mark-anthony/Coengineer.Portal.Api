using Newtonsoft.Json;
using NodaTime;
using NodaTime.Serialization.JsonNet;

namespace Coengineer.Portal.Core
{
    // TODO: Newtonsoft will soon be depricated, must change this implementation to System.Text.Json (cannot use this as of now due to limited capabilities)
    // References: https://github.com/dotnet/runtime/issues/30425
    //             https://github.com/dotnet/runtime/issues/29937
    public static class JsonSerializerExtension
    {
        public static string SerializeEntity<TEntity>(this TEntity entity)
        {
            var settings = GetJsonSerializerSettings();
            var jsonString = JsonConvert.SerializeObject(entity, settings);

            return jsonString;
        }

        public static TEntity DeserializeEntity<TEntity>(this string jsonString)
        {
            var settings = GetJsonSerializerSettings();
            var entityValue = JsonConvert.DeserializeObject<TEntity>(jsonString, settings);

            return entityValue;
        }

        static JsonSerializerSettings GetJsonSerializerSettings()
        {
            var settings = new JsonSerializerSettings();
            settings.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
            settings.WithIsoDateIntervalConverter();
            settings.WithIsoIntervalConverter();

            return settings;
        }

        // TODO: Remove this region once Text.Json is fully functional
        #region System.Text.Json
        //public static string SerializeEntity<TEntity>(this TEntity entity)
        //{
        //    var options = GetJsonSerializerOptions();
        //    var jsonString = JsonSerializer.Serialize(entity, options);

        //    return jsonString;
        //}

        //public static ServiceEntityResponse<TEntity> DeserializeServiceEntityResponse<TEntity>(this string jsonString)
        //{
        //    var options = GetJsonSerializerOptions();
        //    var entityValue = JsonSerializer.Deserialize<ServiceEntityResponse<TEntity>>(jsonString, options);
        //    var jsonElement = JsonSerializer.Deserialize<JsonElement>(jsonString, options);

        //    if (jsonElement.TryGetProperty(nameof(entityValue.Data).ToCamelCase(), out var jsonProperty))
        //        entityValue.Data = JsonSerializer.Deserialize<TEntity>(jsonProperty.GetRawText(), options);

        //    return entityValue;
        //}

        //public static ServiceCollectionResponse<TEntity> DeserializeServiceCollectionResponse<TEntity>(this string jsonString)
        //{
        //    var options = GetJsonSerializerOptions();
        //    var entityValue = JsonSerializer.Deserialize<ServiceCollectionResponse<TEntity>>(jsonString, options);
        //    var jsonElement = JsonSerializer.Deserialize<JsonElement>(jsonString, options);

        //    if (jsonElement.TryGetProperty(nameof(entityValue.Data).ToCamelCase(), out var jsonProperty))
        //        entityValue.Data = JsonSerializer.Deserialize<List<TEntity>>(jsonProperty.GetRawText(), options);

        //    return entityValue;
        //}

        //static JsonSerializerOptions GetJsonSerializerOptions()
        //{
        //    var options = new JsonSerializerOptions();
        //    options.Converters.Add(new NodaTimeConverter());
        //    options.Converters.Add(new GuidConverter());
        //    options.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
        //    options.WithIsoDateIntervalConverter();
        //    options.WithIsoIntervalConverter();
        //    options.WriteIndented = true;

        //    return options;
        //}
        #endregion
    }

    // TODO: Remove this region once Text.Json is fully functional
    #region JsonConverter
    //class NodaTimeConverter : JsonConverter<LocalDateTime>
    //{
    //    public override LocalDateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    //    {
    //        var pattern = LocalDateTimePattern.CreateWithInvariantCulture("yyyy-MM-ddTHH:mm:ss.fff");
    //        var parseResult = pattern.Parse(reader.GetString());
    //        var localDateTime = parseResult.GetValueOrThrow();
    //
    //        return localDateTime;
    //    }
    //
    //    public override void Write(Utf8JsonWriter writer, LocalDateTime value, JsonSerializerOptions options)
    //        => writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:ss.fff", System.Globalization.CultureInfo.InvariantCulture));
    //}
    #endregion
}
