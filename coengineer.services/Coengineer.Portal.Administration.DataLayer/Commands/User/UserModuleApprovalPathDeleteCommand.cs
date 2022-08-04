using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserModuleApprovalPathDeleteCommand : 
        IDbCommand2<UserModuleApprovalPathDeleteCommandModel> { }

    public class UserModuleApprovalPathDeleteCommand : 
        DbCommandBase2<UserModuleApprovalPathDeleteCommandModel>,
        IUserModuleApprovalPathDeleteCommand
    {
        private UserModuleApprovalPath _userModuleApprovalPath;

        public UserModuleApprovalPathDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var moduleCode = _userModuleApprovalPath.ModuleCode;

            await Task.Run(() => DbContext.Remove(_userModuleApprovalPath));

            // Close Pending Approval History
            var context = (DbContext as AdministrationDbContext);
            var orderedQuery = context.ApprovalHistories
                .Where(history => history.UserId.Equals(_cmd.UserId) && history.ModuleCode.Equals(moduleCode))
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
                    ModuleCode = history.ModuleCode,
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
            _userModuleApprovalPath = context.UserModuleApprovalPaths
                .SingleOrDefault(path => path.UserId == _cmd.UserId &&
                               path.ModuleCode == _cmd.ModuleCode &&
                               path.ApprovalPathId == _cmd.ApprovalPathId);

            return !Equals(_userModuleApprovalPath, null) &&
                !(Equals(_cmd.UserId, Guid.Empty) || Equals(_cmd.ModuleCode, EntityType.None));
        }
    }

    public class UserModuleApprovalPathDeleteCommandModel
    {
        public Guid UserId { get; set; }

        public EntityType ModuleCode { get; set; }

        public Guid ApprovalPathId { get; set; }
    }
}
