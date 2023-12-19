using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathUpdateCommand :
        IDbCommand2<ApprovalPathUpdateCommandModel, IdResponseDto>
    { }

    public class ApprovalPathUpdateCommand :
        DbCommandBase2<ApprovalPathUpdateCommandModel, IdResponseDto>,
        IApprovalPathUpdateCommand
    {
        private ApprovalPath _approvalPath;

        public ApprovalPathUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            // Delete Previous
            if (!_approvalPath.ApprovalPathItems.IsNullOrEmpty())
            {
                await Task.Run(() => { DbContext.RemoveRange(_approvalPath.ApprovalPathItems); });
                _approvalPath.ApprovalPathItems = null;
            }

            _approvalPath.Name = _cmd.Name;
            _approvalPath.Description = _cmd.Description;

            var sequenceNumber = 0;
            _approvalPath.ApprovalPathItems ??= new List<ApprovalPathItem>();
            foreach (var item in _cmd.ApprovalPathItems)
            {
                var counter = 0;
                _approvalPath.ApprovalPathItems.Add(new ApprovalPathItem
                {
                    ApprovalOrderNumber = ++sequenceNumber,
                    IsActive = true,
                    ApproverId = item.ApproverId,
                    ApprovalPathId = _approvalPath.Id,
                    ApprovalPathItemStatuses = !item.SubStatuses.IsNullOrEmpty() ?
                        item.SubStatuses.Select(value => new ApprovalPathItemStatus
                        {
                            SubStatus = value,
                            CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                        })
                        .ToArray() : null,
                });
            }

            await Task.Run(() => { DbContext.UpdateRange(_approvalPath); });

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

    public class ApprovalPathUpdateCommandModel
    {
        public Guid? ApprovalPathId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public IEnumerable<ApprovalPathItemCreateDto> ApprovalPathItems { get; set; }
    }
}
