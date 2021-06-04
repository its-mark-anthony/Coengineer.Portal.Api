using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionRequestDto
    {
        /// <summary>
        /// NOTE: This should be populated during Draft
        /// </summary>
        public Guid? UserId { get; set; }

        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }

        public ApprovalAction Action { get; set; }

        public string Comment { get; set; }
    }
}
