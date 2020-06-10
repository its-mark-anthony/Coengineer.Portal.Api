using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Core
{
    public class ObjectNumberConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var readerResult = reader.TokenType == JsonTokenType.Number;
            if (!readerResult)
            {
                var baseReader = options.GetConverter(typeof(JsonElement)) as JsonConverter<JsonElement>;
                return baseReader?.Read(ref reader, typeToConvert, options);
            }

            var convertResult = reader.TryGetInt32(out var intResult);
            if (convertResult) return intResult;

            convertResult = reader.TryGetInt64(out var longResult);
            if (convertResult) return longResult;

            convertResult = reader.TryGetDouble(out var doubleResult);
            if (convertResult) return doubleResult;

            return reader.GetInt16();
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        {
            var baseWriter = options.GetConverter(typeof(JsonElement)) as JsonConverter<JsonElement>;
            baseWriter?.Write(writer, (JsonElement)value, options);
        }
    }
}
