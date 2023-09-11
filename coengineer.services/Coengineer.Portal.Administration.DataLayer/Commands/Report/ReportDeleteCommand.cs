using Coengineer.Portal.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportDeleteCommand : 
        IDbCommand2<ReportDeleteCommandModel> { }

    public class ReportDeleteCommand : 
        DbCommandBase2<ReportDeleteCommandModel>,
        IReportDeleteCommand
    {
        private Report _report;

        public ReportDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            await Task.Run(() => DbContext.Remove(_report));
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _report = context.Reports
                .FirstOrDefault(p => p.Id == _cmd.ReportId);

            return !Equals(_report, null) &&
                !Equals(_cmd.ReportId, Guid.Empty);
        }
    }

    public class ReportDeleteCommandModel
    { 
        public Guid ReportId { get; set; }
    }
}
