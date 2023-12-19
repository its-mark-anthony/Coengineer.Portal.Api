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
    public interface IApprovalPathItemCreateCommand :
        IDbCommand2<ApprovalPathItemCreateCommandModel, IdResponseDto>
    { }

    public class ApprovalPathItemCreateCommand :
        DbCommandBase2<ApprovalPathItemCreateCommandModel, IdResponseDto>,
        IApprovalPathItemCreateCommand
    {
        private ApprovalPath _approvalPath;

        public ApprovalPathItemCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var sequenceNumber = _approvalPath.ApprovalPathItems
                    .Where(item => item.IsActive)
                    .Select(item => item.ApprovalOrderNumber)
                    .DefaultIfEmpty(0)
                    .Max() + 1;

            // Check if exists or inactive
            var entityRef = _approvalPath.ApprovalPathItems
                .FirstOrDefault(item => item.ApproverId.Equals(_cmd.ApproverId));

            entityRef ??= new ApprovalPathItem
            {
                ApprovalPathId = _approvalPath.Id,
                ApproverId = _cmd.ApproverId
            };
            entityRef.IsActive = true;
            entityRef.ApprovalOrderNumber = sequenceNumber;

            if (entityRef.Id.Equals(Guid.Empty))
            {
                var counter = 0;
                entityRef.ApprovalPathItemStatuses = !_cmd.SubStatuses.IsNullOrEmpty() ?
                    _cmd.SubStatuses.Select(value => new ApprovalPathItemStatus
                    {
                        SubStatus = value,
                        CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                    })
                    .ToArray() : null;

                await DbContext.AddAsync(entityRef);
            }
            else
            {
                await Task.Run(() => { DbContext.Update(entityRef); });
            }

            _result.Id = entityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _approvalPath = context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                .SingleOrDefault(entity => entity.Id == _cmd.ApprovalPathId);

            return !Equals(_approvalPath, null) &&
                !Equals(_cmd.ApprovalPathId, Guid.Empty);
        }
    }

    public class ApprovalPathItemCreateCommandModel
    {
        public Guid? ApprovalPathId { get; set; }

        public Guid ApproverId { get; set; }

        public IEnumerable<string> SubStatuses { get; set; }
    }
}
