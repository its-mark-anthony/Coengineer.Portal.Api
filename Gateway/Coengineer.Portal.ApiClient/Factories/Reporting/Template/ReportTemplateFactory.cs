using System.Collections.Generic;

namespace Coengineer.Portal.ApiClient
{
    public static class ReportTemplateFactory
    {
        public static List<IReportTemplate<ReportTemplateModel>> GetReportTemplateInstances()
        {
            return new List<IReportTemplate<ReportTemplateModel>>()
            {
                new TimesheetReportTemplate(),
                new TimeoffReportTemplate()
            };
        }
    }
}
