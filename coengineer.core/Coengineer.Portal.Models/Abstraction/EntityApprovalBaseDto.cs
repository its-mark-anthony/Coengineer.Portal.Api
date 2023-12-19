using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public abstract class EntityApprovalBaseDto : EntityBaseDto
    {
        public bool HasApprovalPath { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }

        public string SubStatus { get; set; }

        public List<ApproverSubStatusesDto> ApproverSubStatuses { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }
    }
}
