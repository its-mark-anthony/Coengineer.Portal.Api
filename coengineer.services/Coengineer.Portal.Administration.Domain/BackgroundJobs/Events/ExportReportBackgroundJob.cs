using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Administration.Domain
{
    public class ExportReportBackgroundJob : BackgroundJobEvent
    {
        public Guid ReportId { get; set; }

        public FileType FileType { get; set; }

        public JobSummaryDto JobSummary { get; set; }
    }
}
