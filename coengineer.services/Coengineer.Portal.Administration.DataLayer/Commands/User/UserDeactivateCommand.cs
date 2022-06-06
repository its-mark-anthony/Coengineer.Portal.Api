using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserDeactivateCommand : 
        IDbCommand2<BaseCriteria, IdResponseDto> { }

    public class UserDeactivateCommand : 
        DbCommandBase2<BaseCriteria, IdResponseDto>,
        IUserDeactivateCommand
    {
        private User _user;

        public UserDeactivateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _user.IsActive = false;

            var context = (DbContext as AdministrationDbContext);
            var approver = context.Approvers
                .SingleOrDefault(approver => approver.UserId.Equals(_user.Id));

            // Deactivate ApprovalPath assigned to User
            if (approver != null)
            {
                var approvalPathIds = context.ApprovalPathItems
                    .Where(approvalPathItem => approvalPathItem.ApproverId.Equals(approver.Id))
                    .Select(approvalPathItems => approvalPathItems.ApprovalPathId)
                    .ToList();

                var approvalPathItems = context.ApprovalPathItems
                    .Where(approvalPathItem => approvalPathItem.ApproverId.Equals(approver.Id))
                    .GroupBy(approvalPathItem => approvalPathItem.ApprovalPathId)
                    .ToList();

                var updatedApprovalPathItems = approvalPathItems
                    .SelectMany(group =>
                    {
                        var sequenceNumber = 0;
                        return group.Select(item =>
                        {
                            if (item.ApproverId == approver.Id)
                            {
                                item.IsActive = false;
                            }
                            else
                            {
                                item.ApprovalOrderNumber = ++sequenceNumber;
                            }
                            return item;
                        });
                    });

                await Task.Run(() => DbContext.UpdateRange(updatedApprovalPathItems));
            }

            await Task.Run(() => DbContext.UpdateRange(_user));

            _result.Id = _user.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _user = context.Users
                .SingleOrDefault(user => user.Id == _cmd.Id);

            return !Equals(_user, null) &&
                !Equals(_cmd.Id, Guid.Empty);
        }
    }
}
