using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class TimesheetDetailsDto : TimesheetDto
    {
        public IEnumerable<string> ApprovedBy { get; set; }
    }
}
