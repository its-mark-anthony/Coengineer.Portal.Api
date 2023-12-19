using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathItemUpdateCommand :
        IDbCommand2<ApprovalPathItemUpdateCommandModel, IdResponseDto>
    { }

    public class ApprovalPathItemUpdateCommand :
        DbCommandBase2<ApprovalPathItemUpdateCommandModel, IdResponseDto>,
        IApprovalPathItemUpdateCommand
    {
        private ApprovalPathItem _approvalPathItem;

        public ApprovalPathItemUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _approvalPathItem.ApproverId = _cmd.ApproverId;

            var counter = 0;
            _approvalPathItem.ApprovalPathItemStatuses = !_cmd.SubStatuses.IsNullOrEmpty() ?
                _cmd.SubStatuses.Select(value => new ApprovalPathItemStatus
                {
                    SubStatus = value,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                })
                .ToArray() : null;

            await Task.Run(() => { DbContext.UpdateRange(_approvalPathItem); });

            _result.Id = _approvalPathItem.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _approvalPathItem = context.ApprovalPathItems
                .SingleOrDefault(item => item.Id == _cmd.ApprovalPathItemId &&
                    item.ApprovalPathId == _cmd.ApprovalPathId);

            return !Equals(_approvalPathItem, null) &&
                !Equals(_cmd.ApprovalPathItemId, Guid.Empty) &&
                !Equals(_cmd.ApprovalPathId, Guid.Empty);
        }
    }

    public class ApprovalPathItemUpdateCommandModel
    {
        public Guid? ApprovalPathItemId { get; set; }
        public Guid? ApprovalPathId { get; set; }

        public Guid ApproverId { get; set; }
        public IEnumerable<string> SubStatuses { get; set; }
    }
}
