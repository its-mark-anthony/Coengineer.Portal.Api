using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ModuleCode
    {
        None = 0,
        Administration,
        Project,
        Timesheet,
        Timeoff,
        User,
        Company,
        Department,
        Task,
        Procurement,
    }
}
