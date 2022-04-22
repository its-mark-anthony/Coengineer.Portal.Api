using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientPurchaseOrderCreateCommand :
        IDbCommand2<ProjectClientPurchaseOrderCreateCommandModel, IdResponseDto>
    { }

    public class ProjectClientPurchaseOrderCreateCommand :
        DbCommandBase2<ProjectClientPurchaseOrderCreateCommandModel, IdResponseDto>,
        IProjectClientPurchaseOrderCreateCommand
    {
        private ProjectClientEngagementPurchaseOrder _createEntityRef;

        public ProjectClientPurchaseOrderCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ProjectClientEngagementPurchaseOrder()
            {
                ClientEngagement = new ProjectClientEngagement()
                {
                    ProjectId = _cmd.ProjectId,
                    Type = ClientEngagementType.PurchaseOrder
                },
                PurchaseOrderNo = _cmd.PurchaseOrderNo,
                Description = _cmd.Description,
                OrderDate = _cmd.OrderDate,
                DueDate = _cmd.DueDate,
                OrderValue = _cmd.OrderValue ?? 0M,
                Status = _cmd.Status,
            };

            await DbContext.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var _project = context.Projects
                .SingleOrDefault(p => p.Id == _cmd.ProjectId);

            return _project != null &&
                !_cmd.ProjectId.Equals(Guid.Empty);
        }
    }

    public class ProjectClientPurchaseOrderCreateCommandModel
    {
        public Guid ProjectId { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string Description { get; set; }
        public Instant OrderDate { get; set; }
        public Instant? DueDate { get; set; }
        public decimal? OrderValue { get; set; }
        public ActionStatus Status { get; set; }
    }
}
