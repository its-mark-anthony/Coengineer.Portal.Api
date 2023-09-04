using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementPatchDto : IPatchable
    {
        public bool? IsApplyGst { get; set; }

        public DateOnly? OrderDate { get; set; }

        public DateOnly? DeliveryDate { get; set; }

        public string Description { get; set; }
    }
}
