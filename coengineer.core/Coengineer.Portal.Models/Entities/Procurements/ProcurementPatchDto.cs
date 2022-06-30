using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementPatchDto : IPatchable
    {
        public bool? IsApplyGst { get; set; }

        public Instant? OrderDate { get; set; }

        public Instant? DeliveryDate { get; set; }

        public string Description { get; set; }
    }
}
