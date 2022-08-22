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
        private readonly IEventBus _eventBus;
        private readonly IAttachmentService _attachmentService;

        private readonly IUserListQuery _userQuery;

        public SaveAttachmentEventHandler(
            IServiceProvider serviceProvider,

            IEventBus eventBus,
            IAttachmentService attachmentService,
            IUserListQuery userQuery)
            : base(serviceProvider)
        {
            _eventBus = eventBus;
            _attachmentService = attachmentService;

            _userQuery = userQuery;
        }

        public async Task Handle(SaveAttachmentEvent @event)
        {
            // Get Executor user information
            var userExecutor = await GetUserAsync(@event.ExecutorUserId);
            if (Equals(userExecutor, null))
                return;

            // Execute Corresponding Job
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobDataSummary)
                .UpdateJobSummary(@event.JobDataSummary)
                .UpdateReferenceObject(@event.JobDataSummary.ReferenceObject)
                .UpdateUserInfo(userExecutor.Id, userExecutor.FullName)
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

                var response = await _attachmentService.UploadAttachmentAsync(request);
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

        public async Task<UserDto> GetUserAsync(Guid? userId)
        {
            try
            {
                if (!userId.HasValue)
                    return null;

                var userQueryCommand = await Task.Run(() => _userQuery
                    .GetQuery(new UserListCriteria() { Id = userId }).FirstOrDefault());

                if (Equals(userQueryCommand, null))
                    return null;

                return userQueryCommand;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> Validate(SaveAttachmentEvent @event)
        {
            return @event.ExecutorUserId != Guid.Empty;
        }
    }
}
