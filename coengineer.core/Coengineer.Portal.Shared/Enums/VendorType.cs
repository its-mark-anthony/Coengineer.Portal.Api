using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum VendorType
    {
        None = 0,
        Electrical,
        SubconLabour,
        PlantHire,
        ControlSystem,
        SoftwareLicence,
        Manufacturer,
        FreightForwarder,
    }
}
