using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementItemCreateDto : ProcurementItemUpdateDto
    {
        [PropertyRequired]
        public Guid ProcurementId { get; set; }

        [PropertyRequired]
        public Guid BudgetId { get; set; }

    }
}
