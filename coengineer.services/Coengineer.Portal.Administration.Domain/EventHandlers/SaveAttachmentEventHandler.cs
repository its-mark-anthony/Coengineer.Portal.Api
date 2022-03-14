using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class SaveAttachmentEventHandler : 
        IntegrationEventHandlerBase,
        IIntegrationEventHandler<SaveAttachmentEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly IEventBus _eventBus;
        private readonly IAttachmentService _attachmentService;

        public SaveAttachmentEventHandler(
            IServiceProvider serviceProvider,

            AdministrationDbContext context,
            IEventBus eventBus,
            IAttachmentService attachmentService)
            : base(serviceProvider)
        {
            _context = context;
            _eventBus = eventBus;
            _attachmentService = attachmentService;
        }

        public async Task Handle(SaveAttachmentEvent @event)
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
                .GetJobFactory(@event.JobDataSummary)
                .UpdateJobSummary(@event.JobDataSummary)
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

                var response = await _attachmentService.SaveAttachmentAsync(request);
                if (response.Succeeded)
                {
                    var jobInfo = new AttachmentJobInfo()
                    {
                        FileName = response.Data.FileName,
                        AttachmentId = response.Data.Id
                    };
                    taskProcessor
                        .SetStatus(JobStatus.Completed)
                        .SetResourceObject(jobInfo);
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

        public async Task<bool> Validate(SaveAttachmentEvent @event)
        {
            return @event.ExecutorUserId != Guid.Empty;
        }
    }
}
