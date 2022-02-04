using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AllocationType
    {
        None = 0,
        ProductsAndMaterials = 1,
        Services = 2,
        Others = 3,
    }
}
