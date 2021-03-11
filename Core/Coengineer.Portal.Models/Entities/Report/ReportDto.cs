using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportDto : EntityBaseDto, IAuditableCreate
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string UserFullName { get; set; }
        
        public string ModuleName { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
