using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class DeleteReportCommand : DbCommandBase<Report>
    {
        private readonly Report _payload;
        private readonly AdministrationDbContext _context;

        public DeleteReportCommand(
            AdministrationDbContext context,
            Report payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<Report>> PerformCommandAsync()
        {
            var deletedEntity = _context.Reports.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Report>.Error(Resource.GetString(CoreResource.EntityDeleteError, "report"));

            return DbResult<Report>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
