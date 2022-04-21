using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectClientContractDeleteCommand :
        IDbCommand2<ProjectClientContractDeleteCommandModel, ProjectClientEngagementContract>
    { }

    public class ProjectClientContractDeleteCommand :
        DbCommandBase2<ProjectClientContractDeleteCommandModel, ProjectClientEngagementContract>,
        IProjectClientContractDeleteCommand
    {
        private ProjectClientEngagementContract _contract;

        public ProjectClientContractDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_contract));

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

    public class ProjectClientContractDeleteCommandModel
    {
        public Guid ContractId { get; set; }
    }
}
