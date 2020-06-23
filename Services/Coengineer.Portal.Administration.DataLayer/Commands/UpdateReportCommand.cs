using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UpdateReportCommand : DbCommandBase<Report>
    {
        private readonly Report _payload;
        private readonly AdministrationDbContext _context;

        public UpdateReportCommand(
            AdministrationDbContext context,
            Report payload)
        {
            _context = context;
            _payload = payload;
        }

        protected async override Task<DbResult<Report>> PerformCommandAsync()
        {
            var updateResult = _context.Reports.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Report>.Error(Resource.GetString(CoreResource.UpdateEntityError, "report"));

            return DbResult<Report>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
