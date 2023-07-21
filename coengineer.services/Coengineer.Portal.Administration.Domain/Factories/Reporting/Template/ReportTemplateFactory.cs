using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Domain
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
