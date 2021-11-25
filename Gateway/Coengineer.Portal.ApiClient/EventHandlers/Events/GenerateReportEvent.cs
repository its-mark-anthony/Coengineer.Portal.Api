using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public class GenerateReportEvent : IntegrationEvent
    {
        public JobSummaryDto JobDataSummary { get; set; }

        public string FileName { get; set; }

        public string MimeType { get; set; }

        public IReportGenerate Request { get; set; }
    }
}
