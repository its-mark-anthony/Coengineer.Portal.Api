using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientContractCreateCommand :
        IDbCommand2<ProjectClientContractCreateCommandModel, IdResponseDto>
    { }

    public class ProjectClientContractCreateCommand :
        DbCommandBase2<ProjectClientContractCreateCommandModel, IdResponseDto>,
        IProjectClientContractCreateCommand
    {
        private ProjectClientEngagementContract _createEntityRef;

        public ProjectClientContractCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ProjectClientEngagementContract()
            {
                ClientEngagement = new ProjectClientEngagement()
                {
                    ProjectId = _cmd.ProjectId,
                    Type = ClientEngagementType.Contract
                },
                ReferenceNo = _cmd.ReferenceNo,
                Description = _cmd.Description,
                ContractValue = _cmd.ContractValue,
                ContractDate = _cmd.ContractDate,
                CompletionDate = _cmd.CompletionDate,
                Status = _cmd.Status,
                RetentionType = _cmd.RetentionType,
                LiquidatedDamages = _cmd.LiquidatedDamages,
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

    public class ProjectClientContractCreateCommandModel
    {
        public Guid ProjectId { get; set; }
        public string ReferenceNo { get; set; }
        public string Description { get; set; }
        public decimal ContractValue { get; set; }
        public Instant ContractDate { get; set; }
        public Instant? CompletionDate { get; set; }
        public ActionStatus Status { get; set; }
        public ContractRetentionType RetentionType { get; set; }
        public ConfirmationStatus LiquidatedDamages { get; set; }
    }
}
