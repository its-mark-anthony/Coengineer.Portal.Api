using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ConfirmationStatus
    {
        No = 0,
        Yes = 1,
    }
}
