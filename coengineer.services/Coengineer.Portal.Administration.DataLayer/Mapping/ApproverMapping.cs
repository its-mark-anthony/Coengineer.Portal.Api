using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ApproverMapping
    {
        public static ApproverDto MapToApproverDto(Approver approver)
        {
            return approver == null ? null : new ApproverDto
            {
                Id = approver.Id,
                UserId = approver.UserId,
                User = UserMapping.MapToUserDto(approver.User),
                CreatedOn = approver.CreatedOn,
                CreatorId = approver.CreatorId,
                CreatedBy = approver.CreatedBy
            };
        }
    }
}
