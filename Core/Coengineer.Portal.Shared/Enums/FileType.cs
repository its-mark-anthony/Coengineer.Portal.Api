using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FileType
    {
        None,
        Pdf,
        Xlsx,
        Csv
    }
}
