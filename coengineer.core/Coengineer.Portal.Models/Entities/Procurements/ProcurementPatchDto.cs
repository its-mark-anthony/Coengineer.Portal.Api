using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementPatchDto : IPatchable
    {
        public bool? IsApplyGst { get; set; }

        public DateOnly? OrderDate { get; set; }

        public DateOnly? DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid? CurrencyId { get; set; }

        public UnitOfMeasurementType? UnitOfMeasurement { get; set; }

        public IEnumerable<Guid> RequestorUserIds { get; set; }

        public ProcurementStatus? ProcurementStatus { get; set; }
    }
}
