using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class ExecuteApprovalActionEventHandler : 
        IntegrationEventHandlerBase, 
        IIntegrationEventHandler<ExecuteApprovalActionEvent>
    {
        //private readonly AdministrationDbContext _context;
        private readonly IEventBus _eventBus;
        private readonly IApprovalService _approvalService;
        private readonly IUserContext _userContext;

        private readonly IUserListQuery _userQuery;

        public ExecuteApprovalActionEventHandler(
            IServiceProvider serviceProvider,

            //AdministrationDbContext context,
            IEventBus eventBus,
            IApprovalService approvalService,
            IUserContext userContext,
            IUserListQuery userQuery)
            : base(serviceProvider)
        {
            //_context = context;
            _eventBus = eventBus;
            _approvalService = approvalService;
            _userContext = userContext;

            _userQuery = userQuery;
        }

        public async Task Handle(ExecuteApprovalActionEvent @event)
        {
            // Get Executor user information
            var userExecutor = await GetUserByEmailAsync(@event.ExecutorEmail);
            if (Equals(userExecutor, null))
                return;

            var requestList = @event.Requests.ToList();

            // Execute Corresponding Job
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobDataSummary)
                .UpdateJobSummary(@event.JobDataSummary)
                .UpdateReferenceObject(@event.JobDataSummary?.ReferenceObject)
                .UpdateUserInfo(userExecutor.Id, userExecutor.FullName)
                .UpdateCompanyId(userExecutor.CompanyId.Value);
            jobProcess.NotifyJobStart();

            // Process each record on approval action based on approval status
            var requestOffsetInSeconds = 0;
            foreach (var request in requestList)
            {
                // Generate task for this approval process and execute the approval action
                var taskProcessor = jobProcess
                    .GenerateTaskProcessor()
                    .SetStatus(JobStatus.InProgress)
                    .SetResourceId(request.EntityId);

                var approvalOption = new ApprovalActionOptionDto()
                {
                    ExecutorUserId = userExecutor.Id,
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
            jobProcess.NotifyJobEnd();
        }

        public async Task<UserDto> GetUserByEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email))
                    return null;

                var userQueryCommand = await Task.Run(() => _userQuery
                    .GetQuery(new UserListCriteria() { Email = email }).FirstOrDefault());

                if (Equals(userQueryCommand, null))
                    return null;

                return userQueryCommand;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> Validate(ExecuteApprovalActionEvent @event)
        {
            return _userContext.UserId != Guid.Empty;
        }
    }
}
