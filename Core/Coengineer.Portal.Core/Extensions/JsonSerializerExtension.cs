using System.Text.Json;

namespace Coengineer.Portal.Core
{
    public static class JsonSerializerExtension
    {
        /// <summary>
        /// Serialize the entity using Newtonsoft.Json
        /// </summary>
        /// <typeparam name="TEntity">The Entity Type to be serialized</typeparam>
        /// <param name="entity">Entity to be serialized</param>
        public static string SerializeEntity<TEntity>(this TEntity entity)
        {
            var options = SerializerUtility.GetJsonSerializerOptions();
            return JsonSerializer.Serialize<TEntity>(entity, options);
        }

        /// <summary>
        /// Deserialize the entity using Newtonsoft.Json
        /// </summary>
        /// <typeparam name="TEntity">The Entity Type to be deserialized</typeparam>
        /// <param name="entity">Entity to be deserialized</param>
        public static TEntity DeserializeEntity<TEntity>(this string jsonString)
        {
            var options = SerializerUtility.GetJsonSerializerOptions();
            return JsonSerializer.Deserialize<TEntity>(jsonString, options);
        }
    }
}
