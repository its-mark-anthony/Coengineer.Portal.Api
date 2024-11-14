using System;
using System.Text.Json.Serialization;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCriteriaDto : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public BudgetType? Type { get; set; }

        public bool? IncludeComputation { get; set; }

        [JsonIgnore]
        public Guid? ProjectId { get; set; }

        [JsonIgnore]
        public Guid? BudgetId { get; set; }
    }
}