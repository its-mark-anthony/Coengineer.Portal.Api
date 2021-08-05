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
    public class ExecuteApprovalActionEventHandler : IIntegrationEventHandler<ExecuteApprovalActionEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly IEventBus _eventBus;
        private readonly IApprovalService _approvalService;

        public ExecuteApprovalActionEventHandler(
            AdministrationDbContext context,
            IEventBus eventBus,
            IApprovalService approvalService)
        {
            _context = context;
            _eventBus = eventBus;
            _approvalService = approvalService;
        }

        public async Task Handle(ExecuteApprovalActionEvent @event)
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
                .UpdateInformation(Resource.GetString(CoreResource.JobApprovalStart, @event.Requests?.Count()))
                .NotifyJobStart();

            // Process each record on approval action based on approval status
            var requestOffsetInSeconds = 0;
            var requestList = @event.Requests.ToList();

            foreach (var request in requestList)
            {
                // Generate task for this approval process and execute the approval action
                var taskProcessor = jobProcess
                    .GenerateTaskProcessor()
                    .SetStatus(JobStatus.InProgress)
                    .SetResourceId(request.EntityId);

                var approvalOption = new ApprovalActionOptionDto()
                {
                    ExecutorUserId = @event.ExecutorUserId.Value,
                    CreatedOn = @event.CreationDate.Plus(Duration.FromSeconds(requestOffsetInSeconds++))
                };
                var approvalHistory = await _approvalService.DispatchApprovalActionAsync(
                    request, approvalOption);
                
                if (approvalHistory.Succeeded)
                {
                    taskProcessor
                        .SetStatus(JobStatus.Completed)
                        .SetResourceObject(approvalHistory.Data);
                }
                else
                {
                    var errorMessages = string.Join(",", approvalHistory.Errors?.Select(error => error.Message));
                    taskProcessor
                        .SetStatus(JobStatus.Failed)
                        .SetInformation(errorMessages);
                }
            }
            jobProcess
                .UpdateInformation(Resource.GetString(CoreResource.JobApprovalEnd, @event.Requests?.Count()))
                .NotifyJobCompletion();
        }

        public async Task<bool> Validate(ExecuteApprovalActionEvent @event)
        {
            var userContext = await UserContext.GetInstanceAsync();
            return userContext.UserId != Guid.Empty;
        }
    }
}
