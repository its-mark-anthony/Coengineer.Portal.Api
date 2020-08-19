using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ActivationStatus
    {
        None = 0,
        Active = 1,
        Inactive = -1
    }
}
