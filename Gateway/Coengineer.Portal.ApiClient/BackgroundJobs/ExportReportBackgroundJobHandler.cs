using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ExportReportBackgroundJobHandler : IBackgroundJobEventHandler<ExportReportBackgroundJob>
    {
        private readonly IReportGenerateDirector _reportGenerateDirector;
        private readonly IApiAttachmentService _attachmentService;

        public ExportReportBackgroundJobHandler(
            IReportGenerateDirector reportGenerateDirector,
            IApiAttachmentService attachmentService)
        {
            _reportGenerateDirector = reportGenerateDirector;
            _attachmentService = attachmentService;
        }

        public async Task HandleAsync(ExportReportBackgroundJob @event)
        {
            if (!_reportGenerateDirector.HasFactory) return;

            var reportManagerMap = new Dictionary<FileType, Func<Task<FileData>>>()
            {
                { FileType.Xlsx, _reportGenerateDirector.GenerateExcelDocumentAsync },
                { FileType.Csv, _reportGenerateDirector.GenerateCsvDocumentAsync },
                { FileType.Pdf, _reportGenerateDirector.GeneratePdfDocumentAsync }
            };

            var result = reportManagerMap.TryGetValue(@event.FileType, out var generateOutput);
            if (!result) return;

            var fileData = await generateOutput();
            await _attachmentService.UploadAttachmentAsync(new AttachmentUploadJobDto()
            {
                EntityId = @event.ReportId,
                EntityType = EntityType.Report,
                Content = fileData.Content,
                FileName = fileData.FileName,

                JobId = @event.JobSummary.JobId,
                ReferenceObject = @event.JobSummary.ReferenceObject
            });
        }
    }
}
