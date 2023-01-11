using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathCloneCommand :
        IDbCommand2<ApprovalPathCloneCommandModel, IdResponseDto>
    { }

    public class ApprovalPathCloneCommand :
        DbCommandBase2<ApprovalPathCloneCommandModel, IdResponseDto>,
        IApprovalPathCloneCommand
    {
        private ApprovalPath _approvalPath;
        private ApprovalPath _cloneEntityRef;

        public ApprovalPathCloneCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            // Delete Previous
            _cloneEntityRef ??= new ApprovalPath();
            _cloneEntityRef.Name = _cmd.Name;
            _cloneEntityRef.Description = _cmd.Description;
            _cloneEntityRef.ApprovalPathItems = _approvalPath.ApprovalPathItems.Select(item =>
            {
                return new ApprovalPathItem
                {
                    IsActive = true,
                    ApproverId = item.ApproverId,
                    ApprovalOrderNumber = item.ApprovalOrderNumber,
                };
            }).ToArray();

            await DbContext.AddAsync(_cloneEntityRef);

            _result.Id = _approvalPath.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _approvalPath = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                .SingleOrDefault(path => path.Id == _cmd.ApprovalPathId);

            return !Equals(_approvalPath, null) &&
                !Equals(_cmd.ApprovalPathId, Guid.Empty);
        }
    }

    public class ApprovalPathCloneCommandModel
    {
        public Guid? ApprovalPathId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
