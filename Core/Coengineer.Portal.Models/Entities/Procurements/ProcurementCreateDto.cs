using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementCreateDto : ProcurementUpdateDto
    {
        [PropertyRequired]
        public string OrderNo { get; set; }

        [PropertyRequired]
        public Guid EntityId { get; set; }

        [PropertyRequired]
        public EntityType EntityType { get; set; }

    }
}
