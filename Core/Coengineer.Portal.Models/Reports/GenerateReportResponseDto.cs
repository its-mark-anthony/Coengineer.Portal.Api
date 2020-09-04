using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class GenerateReportResponseDto
    {
        public IEnumerable<dynamic> Entities { get; set; }

        public int TotalCount { get; set; } = 0;
    }
}
