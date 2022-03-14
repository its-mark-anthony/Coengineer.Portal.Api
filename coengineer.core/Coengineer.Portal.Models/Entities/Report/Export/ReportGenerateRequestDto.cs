using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportGenerateRequestDto
    {
        /// <summary>
        /// The dynamic request filter based on entity request
        /// </summary>
        public dynamic FilterRequest { get; set; }

        public Paging Paging { get; set; }
    }
}
