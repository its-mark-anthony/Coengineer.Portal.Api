using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : EntityBaseDto
    {
        public string ProjectName { get; set; }
        public LocalDateTime StartDate { get; set; }
        public LocalDateTime EndDate { get; set; }
        public int Status { get; set; }
        public Guid Client { get; set; }
        public Guid ProjectManager { get; set; }
        public decimal Hours { get; set; }
        public decimal Cost { get; set; }
        public decimal Billing { get; set; }
    }
}
