using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class GenerateReportResponseDto
    {
        public IEnumerable<dynamic> Entities { get; set; } = new List<dynamic>();

        public int TotalCount { get; set; } = 0;
    }
}
