using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetSaveDto
    {
        public ICollection<ProjectBudgetSaveItemDto> Requests { get; set; }

        //public string Code { get; set; }

        //public Guid ProjectId { get; set; }

        //public Guid? TaskId { get; set; }

        //public Guid? ParentBudgetId { get; set; }

        // Rates are automatically assigned for each of summary list items
    }
}
