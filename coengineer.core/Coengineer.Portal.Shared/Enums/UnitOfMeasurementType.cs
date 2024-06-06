using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UnitOfMeasurementType
    {
        None = 0,
        Piece = 1,
        Box = 2,
        Pack = 3,
    }
}
