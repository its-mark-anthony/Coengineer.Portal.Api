using System;

namespace Coengineer.Portal.Models
{
    public class ReportDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string UserFullName { get; set; }
        
        public string ModuleName { get; set; }
    }
}
