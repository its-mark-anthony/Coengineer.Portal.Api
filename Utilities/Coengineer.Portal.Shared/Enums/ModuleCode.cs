using System;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [Obsolete("Use EntityType instead of ModuleCode")]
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
        Report,
        Procurement
    }
}
