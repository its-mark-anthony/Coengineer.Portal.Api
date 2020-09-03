using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EntityType
    {
        None = 0,
        User = 1,
        Project = 2,
        Task = 3,
        Company = 4,
        Department = 5,
        Timesheet = 6,
        Timeoff = 7,
    }
}
