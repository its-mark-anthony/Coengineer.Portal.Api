using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class UpdateApproverEventHandler : IIntegrationEventHandler<UpdateApproverEvent>
    {
        private readonly ILogger<UpdateApproverEventHandler> _logger;
        private readonly IUserService _userService;
        private readonly IApproverService _approverService;

        public UpdateApproverEventHandler(
            ILogger<UpdateApproverEventHandler> logger,
            IUserService userService,
            IApproverService approverService)
        {
            _logger = logger;
            _userService = userService;
            _approverService = approverService;
        }

        public async Task Handle(UpdateApproverEvent @event)
        {
            var userIdentityResponse = await _userService.GetUserIdentityByIdAsync(@event.UserId);
            if (!userIdentityResponse.IsSuccessful)
            {
                _logger.LogError(string.Join(", ", userIdentityResponse.Errors));
                return;
            }
            if (userIdentityResponse.Data == null)
                return;

            var approverResponse = await _approverService.GetApproverByUserAsync(@event.UserId);
            if (!approverResponse.IsSuccessful)
            {
                _logger.LogError(string.Join(", ", approverResponse.Errors));
                return;
            }

            var approver = approverResponse.Data;
            var userIdentity = userIdentityResponse.Data;
            var approverPermissionCodes = ApprovalUtility.ApproverPermissionCodes;
            var hasApproverPermission = userIdentity.Permissions
                .Any(permissionCode => approverPermissionCodes.Contains(permissionCode));

            if (hasApproverPermission)
            {
                if (approver != null)
                    return;

                var approverCreate = new ApproverCreateDto() { UserId = @event.UserId };
                var createResponse = await _approverService.CreateEntityAsync(approverCreate);
                if (!createResponse.IsSuccessful)
                {
                    _logger.LogError(string.Join(", ", createResponse.Errors));
                    return;
                }
            }
            else
            {
                if (approver == null)
                    return;

                var deleteResponse = await _approverService.DeleteEntityAsync(approver.Id);
                if (!deleteResponse.IsSuccessful)
                {
                    _logger.LogError(string.Join(", ", deleteResponse.Errors));
                    return;
                }
            }
        }
    }
}
