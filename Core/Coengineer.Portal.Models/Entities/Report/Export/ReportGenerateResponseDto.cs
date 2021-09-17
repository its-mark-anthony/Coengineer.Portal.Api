using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ReportGenerateResponseDto
    {
        /// <summary>
        /// The dynamic output based on entity response
        /// </summary>
        public IEnumerable<dynamic> Entities { get; set; }
    }
}
