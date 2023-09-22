using System.Text.Json.Serialization;

namespace Coengineer.Portal.Idp.Models.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ApplicationBit
    {
        None = 0x000,
        Auth = 0x001,
        Administration = 0x002,
        EngineeringDb = 0x004
    }
}

