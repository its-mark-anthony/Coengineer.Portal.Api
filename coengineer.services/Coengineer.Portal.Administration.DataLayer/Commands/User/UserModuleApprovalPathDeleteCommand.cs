using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserModuleApprovalPathDeleteCommand : 
        IDbCommand2<UserModuleApprovalPathDeleteCommandModel> { }

    public class UserModuleApprovalPathDeleteCommand : 
        DbCommandBase2<UserModuleApprovalPathDeleteCommandModel>,
        IUserModuleApprovalPathDeleteCommand
    {
        private EntityModuleApprovalPath _userModuleApprovalPath;

        public UserModuleApprovalPathDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var moduleCode = _userModuleApprovalPath.TargetEntityType;

            await Task.Run(() => DbContext.Remove(_userModuleApprovalPath));

            // Close Pending Approval History
            var context = (DbContext as AdministrationDbContext);
            var orderedQuery = context.ApprovalHistories
                .Include(h => h.ApprovalStatuses)
                .Where(history => history.UserId.Equals(_cmd.UserId) && history.TargetEntityType.Equals(moduleCode))
                .OrderByDescending(entity => entity.CreatedOn);

            var approvalHistories = orderedQuery.Where(source => !orderedQuery.Any(target =>
                        source.EntityId == target.EntityId &&
                        source.BatchNumber <= target.BatchNumber &&
                        source.CreatedOn < target.CreatedOn))
                .Where(history => history.EntityStatus.Equals(ApprovalStatus.WaitingForApproval))
                .ToList();

            if (!approvalHistories.IsNullOrEmpty())
            {
                var creatorId = UserContext.UserId;
                var creatorName = UserContext.FullName;
                var createApprovalHistory = approvalHistories.Select(history => new ApprovalHistory
                {
                    ActionStatus = ApprovalAction.Draft,
                    BatchNumber = history.BatchNumber + 1,
                    EntityId = history.EntityId,
                    TargetEntityType = history.TargetEntityType,
                    Comment = string.Empty,
                    CreatorId = creatorId,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    CreatedBy = creatorName,
                    UserId = _cmd.UserId,
                    EntityReferenceId = history.EntityReferenceId,
                    EntityStatus = ApprovalStatus.Drafted,
                });
                await DbContext.AddRangeAsync(createApprovalHistory);
            }
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userModuleApprovalPath = context.EntityModuleApprovalPaths
                .SingleOrDefault(path => path.EntityId == _cmd.UserId &&
                               path.EntityType == EntityType.User &&
                               path.TargetEntityType == _cmd.TargetEntityType &&
                               path.ApprovalPathId == _cmd.ApprovalPathId);

            return !Equals(_userModuleApprovalPath, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) || Equals(_cmd.TargetEntityType, EntityType.None));
        }
    }

    public class UserModuleApprovalPathDeleteCommandModel
    {
        public Guid UserId { get; set; }

        public EntityType TargetEntityType { get; set; }

        public Guid ApprovalPathId { get; set; }
    }
}
