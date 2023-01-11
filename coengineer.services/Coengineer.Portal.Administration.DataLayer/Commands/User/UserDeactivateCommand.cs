using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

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
                var approvalPaths = await context.ApprovalPaths
                    .Include(path => path.ApprovalPathItems)
                    .Where(path => path.ApprovalPathItems.Any(item => item.ApproverId.Equals(approver.Id)))
                    .ToListAsync();

                foreach(var approvalPath in approvalPaths)
                {
                    var sequenceNumber = 0;
                    var approvalPathItems = approvalPath.ApprovalPathItems
                        .OrderBy(item => item.ApprovalOrderNumber)
                        .Select(item =>
                        {
                            if (item.ApproverId == approver.Id || !item.IsActive)
                                item.IsActive = false;
                            else
                                item.ApprovalOrderNumber = ++sequenceNumber;
                            return item;
                        }).ToArray();

                    await Task.Run(() => DbContext.UpdateRange(approvalPathItems));
                }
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
