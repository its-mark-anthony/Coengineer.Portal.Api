using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathCreateCommand :
        IDbCommand2<ApprovalPathCreateCommandModel, IdResponseDto>
    { }

    public class ApprovalPathCreateCommand :
        DbCommandBase2<ApprovalPathCreateCommandModel, IdResponseDto>,
        IApprovalPathCreateCommand
    {
        private ApprovalPath _createEntityRef;

        public ApprovalPathCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var sequenceNumber = 0;

            _createEntityRef ??= new ApprovalPath();
            _createEntityRef.Name = _cmd.Name;
            _createEntityRef.Description = _cmd.Description;
            _createEntityRef.ApprovalPathItems = _cmd.ApprovalPathItems.Select(item =>
            {
                var counter = 0;
                return new ApprovalPathItem
                {
                    IsActive = true,
                    ApproverId = item.ApproverId,
                    ApprovalOrderNumber = ++sequenceNumber,
                    ApprovalPathItemStatuses = !item.SubStatuses.IsNullOrEmpty() ?
                        item.SubStatuses.Select(value => new ApprovalPathItemStatus
                        {
                            SubStatus = value,
                            CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow.AddSeconds(++counter))
                        })
                        .ToArray() : null,
                };
            }).ToArray();

            await DbContext.AddAsync(_createEntityRef);

            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            return !string.IsNullOrWhiteSpace(_cmd.Name) &&
                !_cmd.ApprovalPathItems.IsNullOrEmpty();
        }
    }

    public class ApprovalPathCreateCommandModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IEnumerable<ApprovalPathItemCreateCommandModel> ApprovalPathItems { get; set; }
    }
}
