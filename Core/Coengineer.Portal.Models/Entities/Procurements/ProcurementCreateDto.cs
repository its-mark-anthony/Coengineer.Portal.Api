using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementCreateDto : ProcurementUpdateDto
    {
        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
