using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class UpdateApproverEventHandler : 
        IntegrationEventHandlerBase,
        IIntegrationEventHandler<UpdateApproverEvent>
    {
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateApproverEventHandler> _logger;
        private readonly IUserService _userService;
        private readonly IApproverService _approverService;
        private readonly IApprovalPathService _approvalPathService;
        private readonly AdministrationDbContext _context;

        public UpdateApproverEventHandler(
            IServiceProvider serviceProvider,

            AdministrationDbContext context,
            IMapper mapper,
            ILogger<UpdateApproverEventHandler> logger,
            IUserService userService,
            IApproverService approverService,
            IApprovalPathService approvalPathService)
            : base(serviceProvider)
        {
            _mapper = mapper;
            _logger = logger;
            _context = context;

            _userService = userService;
            _approverService = approverService;
            _approvalPathService = approvalPathService;
        }

        public async Task Handle(UpdateApproverEvent @event)
        {
            var userIdentityResponse = await _userService.GetUserIdentityByIdAsync(@event.UserId);
            if (!userIdentityResponse.Succeeded)
            {
                _logger.LogError(string.Join(", ", userIdentityResponse.Errors));
                return;
            }
            if (userIdentityResponse.Data == null)
                return;

            var approverResponse = await _approverService.GetApproverByUserAsync(@event.UserId);
            if (!approverResponse.Succeeded)
            {
                _logger.LogError(string.Join(", ", approverResponse.Errors));
                return;
            }

            var approver = approverResponse.Data;
            var userIdentity = userIdentityResponse.Data;
            var approverPermissionCodes = ApprovalUtility.ApproverPermissionCodes;
            var hasApproverPermission = userIdentity.Permissions?
                .Any(permissionCode => approverPermissionCodes.Contains(permissionCode)) ?? false;

            if (hasApproverPermission)
            {
                if (approver != null)
                    return;

                var approverCreate = new ApproverCreateDto() { UserId = @event.UserId };
                var createResponse = await _approverService.CreateApproverAsync(approverCreate);
                if (!createResponse.Succeeded)
                {
                    _logger.LogError(string.Join(", ", createResponse.Errors));
                    return;
                }
            }
            else
            {
                if (approver == null)
                    return;

                var approvalPathResponse = await _approvalPathService.GetEntitiesByApproverAsync(approver.Id);
                var deleteResponse = await _approverService.DeleteEntityAsync(approver.Id);
                if (!deleteResponse.Succeeded)
                {
                    _logger.LogError(string.Join(", ", deleteResponse.Errors));
                    return;
                }

                if (approvalPathResponse.Succeeded)
                {
                    var itemsForDeletion = approvalPathResponse.Data
                        .SelectMany(path => path.ApprovalPathItems)
                        .Where(item => item.ApproverId == approver.Id);
                    var deleteItemPayload = _mapper.Map<ApprovalPathItem[]>(itemsForDeletion);
                    var deleteItemCommand = new DeleteEntitiesCommand<ApprovalPathItem>(_context, deleteItemPayload);
                    var deleteItemResponse = await deleteItemCommand.ExecuteAsync();
                    if (deleteItemResponse.Failed)
                    {
                        _logger.LogError(deleteItemResponse.ErrorMessage);
                        return;
                    }

                    var pathsForUpdate = approvalPathResponse.Data.Select(path =>
                    {
                        var sequenceNumber = 0;
                        path.ApprovalPathItems = path.ApprovalPathItems
                            .Where(item => item.ApproverId != approver.Id)
                            .Select(approvalPathItem =>
                            {
                                approvalPathItem.Approver = null;
                                approvalPathItem.ApprovalOrderNumber = ++sequenceNumber;
                                return approvalPathItem;
                            });
                        return path;
                    });

                    var updatePathPayload = _mapper.Map<ApprovalPath[]>(pathsForUpdate);
                    var updateCommand = new UpdateEntitiesCommand<ApprovalPath>(_context, updatePathPayload);
                    var updateResponse = await updateCommand.ExecuteAsync();
                    if (updateResponse.Failed)
                    {
                        _logger.LogError(updateResponse.ErrorMessage);
                        return;
                    }
                }
            }
        }

        public async Task<bool> Validate(UpdateApproverEvent @event)
        {
            return true;
        }
    }
}
