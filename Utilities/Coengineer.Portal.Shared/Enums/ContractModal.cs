using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ContractModal
    {
        None = 0,
        LumpSum = 1,
        TimeAndMaterials = 2
    }
}
