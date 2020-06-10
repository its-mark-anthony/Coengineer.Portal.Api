using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Core
{
    public class ObjectBooleanConverter : JsonConverter<object>
    {
        private readonly IDictionary<JsonTokenType, bool> _boolTypesDictionary;

        public ObjectBooleanConverter()
        {
            _boolTypesDictionary = new Dictionary<JsonTokenType, bool>()
            {
                { JsonTokenType.True, true },
                { JsonTokenType.False, false }
            };
        }

        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var readerResult = _boolTypesDictionary.TryGetValue(reader.TokenType, out var readerValue);
            if (!readerResult)
            {
                var baseReader = options.GetConverter(typeof(JsonElement)) as JsonConverter<JsonElement>;
                return baseReader?.Read(ref reader, typeToConvert, options);
            }
            return readerValue;
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        {
            var baseWriter = options.GetConverter(typeof(JsonElement)) as JsonConverter<JsonElement>;
            baseWriter?.Write(writer, (JsonElement)value, options);
        }
    }
}
