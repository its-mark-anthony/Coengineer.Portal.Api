using System;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalProcessor
    {
        public Guid? PreviousApproverId { get; set; }

        public string PreviousApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }

        public bool? IsPendingOnOthers { get; set; }

        public bool IsUnderMyApproval { get; set; }

        [JsonIgnore]
        public string NextApproverSubStatus { get; set; }
    }
}
