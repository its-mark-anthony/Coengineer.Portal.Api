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
    public interface IApprovalHistoryUpdateCommand :
        IDbCommand2<ApprovalHistoryUpdateCommandModel, ApprovalHistoryDto>
    { }

    public class ApprovalHistoryUpdateCommand :
        DbCommandBase2<ApprovalHistoryUpdateCommandModel, ApprovalHistoryDto>,
        IApprovalHistoryUpdateCommand
    {
        private ApprovalHistory _approvalHistoryItem;

        public ApprovalHistoryUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _approvalHistoryItem.UserId = _cmd.UserId;
            _approvalHistoryItem.ApproverId = _cmd.ApproverId;
            _approvalHistoryItem.EntityReferenceId = _cmd.EntityReferenceId;
            _approvalHistoryItem.EntityId = _cmd.EntityId;
            _approvalHistoryItem.EntityStatus = _cmd.EntityStatus;
            _approvalHistoryItem.ActionStatus = _cmd.ActionStatus;
            _approvalHistoryItem.Comment = _cmd.Comment;
            _approvalHistoryItem.TargetEntityType = _cmd.TargetEntityType;
            _approvalHistoryItem.CreatorId = _cmd.CreatorId;
            _approvalHistoryItem.CreatedBy = _cmd.CreatedBy;
            _approvalHistoryItem.CreatedOn = _cmd.CreatedOn;
            _approvalHistoryItem.NextApprover = _cmd.NextApprover;
            _approvalHistoryItem.NextApproverId = _cmd.NextApproverId;
            if (!string.IsNullOrEmpty(_cmd.SubStatus))
            {
                _approvalHistoryItem.ApprovalStatuses ??= new List<ApprovalHistoryStatus>();
                _approvalHistoryItem.ApprovalStatuses.Add(new ApprovalHistoryStatus
                { 
                    SubStatus = _cmd.SubStatus,
                    CreatorId = UserContext.UserId,
                    CreatedBy = UserContext.FullName,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                });
            }

            await Task.Run(() => { DbContext.UpdateRange(_approvalHistoryItem); });

            _result = ApprovalHistoryMapping.MapToApproverHistoryDto(_approvalHistoryItem);
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _approvalHistoryItem = context.ApprovalHistories
                .Include(h => h.ApprovalStatuses)
                .SingleOrDefault(approvalHistory => approvalHistory.Id == _cmd.ApprovalHistoryId);

            return !Equals(_approvalHistoryItem, null) &&
                !Equals(_cmd.ApprovalHistoryId, Guid.Empty);
        }
    }

    public class ApprovalHistoryUpdateCommandModel
    {
        public Guid? ApprovalHistoryId { get; set; }

        public Guid UserId { get; set; }
        public Guid? ApproverId { get; set; }
        public Guid? EntityReferenceId { get; set; }
        public Guid EntityId { get; set; }
        public ApprovalStatus EntityStatus { get; set; }
        public ApprovalAction ActionStatus { get; set; }
        public string Comment { get; set; }
        public EntityType TargetEntityType { get; set; }
        public int BatchNumber { get; set; }
        public Guid? CreatorId { get; set; }
        public string CreatedBy { get; set; }
        public Instant CreatedOn { get; set; }
        public string NextApprover { get; set; }
        public Guid? NextApproverId { get; set; }
        public string SubStatus { get; set; }
    }
}
