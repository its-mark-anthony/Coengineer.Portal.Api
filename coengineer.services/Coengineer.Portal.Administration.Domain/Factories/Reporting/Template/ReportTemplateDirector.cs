namespace Coengineer.Portal.Administration.Domain
{
    public class ReportTemplateDirector
    {
        private readonly IReportTemplate<ReportTemplateModel> _reportTemplate;

        public ReportTemplateDirector(
            IReportTemplate<ReportTemplateModel> reportTemplate)
        {
            _reportTemplate = reportTemplate;
        }

        public ReportTemplateModel GenerateTemplate()
        {
            _reportTemplate.BuildFilterGroups();
            _reportTemplate.BuildColumnGroups();

            return _reportTemplate.GetTemplate();
        }
    }
}
