using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class GenerateReportEventHandler : IIntegrationEventHandler<GenerateReportEvent>
    {
        private readonly IEventBus _eventBus;
        private readonly IApiAttachmentService _apiAttachmentService;

        public GenerateReportEventHandler(
            IEventBus eventBus,
            IApiAttachmentService apiAttachmentService)
        {
            _eventBus = eventBus;
            _apiAttachmentService = apiAttachmentService;
        }

        public async Task Handle(GenerateReportEvent @event)
        {
            // Execute Corresponding Job
            var userContext = await UserContext.GetInstanceAsync();
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobDataSummary.JobType, @event.JobDataSummary.JobId)
                .UpdateReferenceObject(@event.JobDataSummary.ReferenceObject)
                .UpdateUserInfo(userContext.UserId, userContext.FullName)
                .UpdateCompanyId(userContext.CompanyId.Value);

            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentStart, 1))
                .NotifyJobStart();

            var reportGenerate = @event.Request;
            var reportDetails = @event.Request.GetReportDetails();

            var taskProcessor = jobProcess
                .GenerateTaskProcessor()
                .SetStatus(JobStatus.InProgress)
                .SetResourceId(reportDetails.Id);

            // Execute report generate
            await reportGenerate.BuildHeaderAsync();
            await reportGenerate.BuildContentAsync();
            await reportGenerate.BuildFooterAsync();

            var generatedReportContent = ExportUtility.ExportCsv(
                reportGenerate.GetReportDataTable());

            var attachmentRespose = await _apiAttachmentService
                .UploadAttachmentAsync(new()
                {
                    EntityId = reportDetails.Id,
                    EntityType = EntityType.Report,
                    FileName = @event.FileName,
                    MimeType = @event.MimeType,
                    Content = generatedReportContent
                });

            if (attachmentRespose.Succeeded)
            {
                var jobInfo = new AttachmentJobInfo()
                {
                    FileName = attachmentRespose.Data.FileName,
                    AttachmentId = attachmentRespose.Data.Id
                };
                taskProcessor
                    .SetStatus(JobStatus.Completed)
                    .SetResourceObject(jobInfo);
            }
            else
            {
                var errorMessages = string.Join(",", 
                    attachmentRespose.Errors?.Select(error => error.Message));
                taskProcessor
                    .SetStatus(JobStatus.Failed)
                    .SetInformation(errorMessages);
            }

            // Notify Job Completion
            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentEnd, 1))
                .NotifyJobEnd();
        }

        public async Task<bool> Validate(GenerateReportEvent @event)
        {
            var userContext = await UserContext.GetInstanceAsync();
            return userContext.UserId != Guid.Empty;
        }
    }
}
