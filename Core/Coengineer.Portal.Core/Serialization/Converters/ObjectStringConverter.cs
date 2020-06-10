using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Core
{
    public class ObjectStringConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var readerResult = reader.TokenType == JsonTokenType.String;
            if (!readerResult)
            {
                var baseReader = options.GetConverter(typeof(JsonElement)) as JsonConverter<JsonElement>;
                return baseReader?.Read(ref reader, typeToConvert, options);
            }
            return reader.GetString();
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        {
            var baseWriter = options.GetConverter(typeof(JsonElement)) as JsonConverter<JsonElement>;
            baseWriter?.Write(writer, (JsonElement)value, options);
        }
    }
}
