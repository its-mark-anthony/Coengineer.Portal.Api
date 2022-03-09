using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid? CompanyId { get; set; }

        public string CompanyName { get; set; }

        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public string ProjectManagerName { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public int? DisplayOrder { get; set; }

        public decimal ActualHours {
            get
            {
                var totalHours = 0M;
                if (Tasks != null && Tasks.Any())
                {
                    foreach (var task in Tasks)
                        totalHours += task.TotalActualHours;
                }
                return totalHours;
            }
        }

        public decimal EstimatedHours {
            get
            {
                var totalHours = 0M;
                if (Tasks != null && Tasks.Any())
                {
                    foreach (var task in Tasks)
                        totalHours += task.EstimatedHours.HasValue ? task.EstimatedHours.Value : 0;
                }
                return totalHours;
            }
        }

        public decimal? TotalContractValue { get; set; }

        public ICollection<ProjectTaskDto> Tasks { get; set; }

        public EntityModuleApprovalPathDto EntityModuleApprovalPath { get; set; }
    }
}
