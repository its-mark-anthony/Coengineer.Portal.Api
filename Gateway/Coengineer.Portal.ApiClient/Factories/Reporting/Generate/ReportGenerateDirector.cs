using System;
using System.Data;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ReportGenerateDirector
    {
        private readonly IReportGenerate _reportGenerate;

        public ReportGenerateDirector(IReportGenerate reportGenerate)
        {
            _reportGenerate = reportGenerate;
        }

        public async Task<ReportGenerateModel> GenerateViewTable()
        {
            await _reportGenerate.BuildContentAsync();

            return _reportGenerate.GetReportGenerateModel();
        }

        public async Task GenerateExcelDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReportGenerateModel();
            if (generatedReport == null) { return; }

            // Add the excel document algorithm here and dispatch
            // the job containing the documentid to download from cdn
        }

        public async Task GeneratePdfDocument()
        {
            await _reportGenerate.BuildHeaderAsync();
            await _reportGenerate.BuildContentAsync();
            await _reportGenerate.BuildFooterAsync();

            var generatedReport = _reportGenerate.GetReportGenerateModel();
            if (generatedReport == null) { return; }

            // Add the Pdf document algorithm here and dispatch
            // the job containing the documentid to download from cdn
        }

        public async Task<JobSummaryDto> GenerateCsvDocument(
            IEventBus eventBus,
            ReportExportRequestDto export)
        {

            // TODO(apascual): add filename and type here
            var eventPayload = new GenerateReportEvent()
            {
                Request = _reportGenerate,
                FileName = $"",
                MimeType = "",
                JobDataSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.ReportAttachment,
                    ReferenceObject = export.ReferenceObject
                }
            };
            eventBus.Publish(eventPayload);

            return await Task.Run(() => eventPayload.JobDataSummary);
        }
    }
}
