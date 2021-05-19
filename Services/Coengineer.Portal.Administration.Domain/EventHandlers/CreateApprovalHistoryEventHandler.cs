using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.JobCore;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class CreateApprovalHistoryEventHandler : IIntegrationEventHandler<CreateApprovalHistoryEvent>
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateApprovalHistoryEventHandler> _logger;
        private readonly IEventBus _eventBus;

        public CreateApprovalHistoryEventHandler(
            AdministrationDbContext context,
            ILogger<CreateApprovalHistoryEventHandler> logger,
            IMapper mapper,
            IEventBus eventBus)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _eventBus = eventBus;
        }

        public async Task Handle(CreateApprovalHistoryEvent @event)
        {
            Guid? resourceId = null;
            ApprovalHistoryCreateDto resourceObject = null;
            if (@event.ApprovalHistoryCreates.Count() == 1)
            {
                resourceId = (Guid?)@event.ApprovalHistoryCreates.FirstOrDefault().EntityId;
                resourceObject = @event.ApprovalHistoryCreates.FirstOrDefault();
            }

            var jobProcess = JobFactoryManager<ApprovalHistoryCreateDto>
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobType, @event.JobId)
                .UpdateResourceInfo(resourceId, resourceObject)
                .UpdateReferenceInfo(@event.JobReferenceObject);

            jobProcess.NotifyJobStart();

            foreach (var approvalCreate in @event.ApprovalHistoryCreates)
            {
                var entity = _mapper.Map<ApprovalHistory>(approvalCreate);
                var queryRequest = new Request<ApprovalHistoriesCriteria>(new ApprovalHistoriesCriteria()
                {
                    ModuleCode = entity.ModuleCode,
                    EntityId = entity.EntityId,
                });
                var query = new GetApprovalHistoriesQuery(_context, queryRequest);
                var queryResponse = await query.ExecuteQueryAsync();
                if (queryResponse.Failed)
                {
                    _logger.LogError(queryResponse.ErrorMessage);
                    jobProcess.NotifyJobFailure();
                    return;
                }

                entity.BatchNumber = 1;
                var latestQuery = queryResponse.Data
                    .OrderBy(history => history.ApprovedOn)
                    .LastOrDefault();
                if (latestQuery != null)
                {
                    if (entity.EntityStatus == ApprovalStatus.Drafted
                        && latestQuery.EntityStatus != ApprovalStatus.Drafted)
                    {
                        continue;
                    }

                    if (latestQuery.EntityStatus == ApprovalStatus.Drafted
                        && entity.EntityStatus == ApprovalStatus.Drafted)
                    {
                        latestQuery.Comment = entity.Comment;
                        latestQuery.ApprovedOn = entity.ApprovedOn;

                        var updateCommand = new UpdateEntitiesCommand<ApprovalHistory>(_context, latestQuery);
                        var updateResponse = await updateCommand.ExecuteAsync();
                        if (updateResponse.Failed)
                        {
                            _logger.LogError(updateResponse.ErrorMessage);
                            jobProcess.NotifyJobFailure();
                            return;
                        }

                        continue;
                    }
                    else
                    {
                        entity.BatchNumber = latestQuery.BatchNumber;
                        if (entity.ActionStatus == ApprovalAction.Submit)
                            entity.BatchNumber += 1;
                    }
                }

                var command = new CreateEntitiesCommand<ApprovalHistory>(_context, entity);
                var response = await command.ExecuteAsync();
                if (response.Failed)
                {
                    _logger.LogError(response.ErrorMessage);
                    jobProcess.NotifyJobFailure();
                    return;
                }
            }

            jobProcess.NotifyJobCompletion();
        }
    }
}
