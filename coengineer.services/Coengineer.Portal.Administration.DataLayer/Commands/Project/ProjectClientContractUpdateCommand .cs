using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientContractUpdateCommand :
        IDbCommand2<ProjectClientContractUpdateCommandModel, ProjectClientEngagementContract>
    { }

    public class ProjectClientContractUpdateCommand :
        DbCommandBase2<ProjectClientContractUpdateCommandModel, ProjectClientEngagementContract>,
        IProjectClientContractUpdateCommand
    {
        private ProjectClientEngagementContract _contract;

        public ProjectClientContractUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _contract.ReferenceNo = _cmd.ReferenceNo;
            _contract.Description = _cmd.Description;
            _contract.ContractValue = _cmd.ContractValue;
            _contract.ContractDate = _cmd.ContractDate;
            _contract.CompletionDate = _cmd.CompletionDate;
            _contract.Status = _cmd.Status;
            _contract.RetentionType = _cmd.RetentionType;
            _contract.LiquidatedDamages = _cmd.LiquidatedDamages;

            await Task.Run(() => DbContext.UpdateRange(_contract));
            _result = _contract;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _contract = context.ProjectClientEngagementContracts
                .Include(contract => contract.Attachments)
                .SingleOrDefault(contract => contract.Id == _cmd.ContractId);

            return _contract != null &&
                !_cmd.ContractId.Equals(Guid.Empty);
        }
    }

    public class ProjectClientContractUpdateCommandModel
    {
        public Guid ContractId { get; set; }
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
