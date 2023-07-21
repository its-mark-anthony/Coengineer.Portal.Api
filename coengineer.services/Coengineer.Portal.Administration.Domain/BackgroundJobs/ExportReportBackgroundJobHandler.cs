using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class ExportReportBackgroundJobHandler : IBackgroundJobEventHandler<ExportReportBackgroundJob>
    {
        private readonly IEventBus _eventBus;
        private readonly IUserContext _userContext;
        private readonly ILogger<ExportReportBackgroundJobHandler> _logger;

        private readonly IReportGenerateDirector _reportGenerateDirector;
        private readonly IAttachmentService _attachmentService;

        public ExportReportBackgroundJobHandler(
            IEventBus eventBus,
            IUserContext userContext,
            ILogger<ExportReportBackgroundJobHandler> logger,

            IAttachmentService attachmentService,
            IReportGenerateDirector reportGenerateDirector)
        {
            _eventBus = eventBus;
            _userContext = userContext;
            _logger = logger;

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

            // Execute Corresponding Job
            @event.JobSummary.JobType = JobType.ReportAttachment;
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobSummary)
                .UpdateJobSummary(@event.JobSummary)
                .UpdateReferenceObject(@event.JobSummary.ReferenceObject)
                .UpdateUserInfo(_userContext.UserId, _userContext.FullName)
                .UpdateCompanyId(_userContext.CompanyId);

            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentStart, 1))
                .NotifyJobStart();

            // Generate the output and upload the attachments
            var fileData = generateOutput().Result;

            var taskProcessor = jobProcess
                .GenerateTaskProcessor()
                .SetStatus(JobStatus.InProgress)
                .SetResourceId(@event.ReportId);

            var attachmentResult = _attachmentService.UploadAttachmentAsync(new AttachmentUploadDto()
                {
                    EntityId = @event.ReportId,
                    EntityType = EntityType.Report,
                    Content = fileData.Content,
                    FileName = fileData.FileName
                });

            if (attachmentResult.Result.Succeeded)
            {
                var jobInfo = new AttachmentJobInfo()
                {
                    FileName = attachmentResult.Result.Data.FileName,
                    AttachmentId = attachmentResult.Result.Data.Id
                };
                taskProcessor
                    .SetStatus(JobStatus.Completed)
                    .SetResourceObject(jobInfo);
            }
            else
            {
                var errorMessages = string.Join(",", attachmentResult.Result
                    .Errors?.Select(error => error.Message));
                taskProcessor
                    .SetStatus(JobStatus.Failed)
                    .SetInformation(errorMessages);
            }

            // Notify job completion
            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentEnd, 1))
                .NotifyJobEnd();
        }
    }
}
