using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;


namespace Coengineer.Portal.Administration.Domain
{
    public class ExecuteAttachmentActionEventHandler : IIntegrationEventHandler<ExecuteAttachmentActionEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly IEventBus _eventBus;
        private readonly IAttachmentService _attachmentService;

        public ExecuteAttachmentActionEventHandler(
            AdministrationDbContext context,
            IEventBus eventBus,
            IAttachmentService attachmentService)
        {
            _context = context;
            _eventBus = eventBus;
            _attachmentService = attachmentService;
        }

        public async Task Handle(ExecuteAttachmentActionEvent @event)
        {
            // Get Executor user information
            var userCriteria = new UsersCriteria() { Id = @event.ExecutorUserId };
            var userQuery = new GetUsersQuery(_context, new Request<UsersCriteria>(userCriteria));
            var userResult = await userQuery.ExecuteQueryAsync();
            if (userResult.Failed || userResult.Data.IsNullOrEmpty())
            {
                return;
            }
            var userExecutor = userResult.Data.FirstOrDefault();

            // Execute Corresponding Job
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobDataSummary.JobType, @event.JobDataSummary.JobId)
                .UpdateReferenceObject(@event.JobDataSummary.ReferenceObject)
                .UpdateUserInfo(userExecutor.Id, userExecutor.GenerateDisplayName())
                .UpdateCompanyId(userExecutor.CompanyId.Value);

            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentStart, @event.Requests?.Count()))
                .NotifyJobStart();

            var requestList = @event.Requests.ToList();
            foreach (var request in requestList)
            {
                var taskProcessor = jobProcess
                    .GenerateTaskProcessor()
                    .SetStatus(JobStatus.InProgress)
                    .SetResourceId(request.EntityId);

                // TODO: Connect to CDN and save the Base 64 string content.



                // Re-create the Attachments on DB
                var response = await _attachmentService.DispatchAttachmentActionAsync(request);

                if (response.Succeeded)
                {
                    taskProcessor
                        .SetStatus(JobStatus.Completed)
                        .SetResourceObject(response.Data);
                }
                else
                {
                    var errorMessages = string.Join(",", response.Errors?.Select(error => error.Message));
                    taskProcessor
                        .SetStatus(JobStatus.Failed)
                        .SetInformation(errorMessages);
                }
            }
            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobAttachmentEnd, @event.Requests?.Count()))
                .NotifyJobEnd();
        }

        public async Task<bool> Validate(ExecuteAttachmentActionEvent @event)
        {
            var userContext = await UserContext.GetInstanceAsync();
            return userContext.UserId != Guid.Empty;
        }
    }
}
