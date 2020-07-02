using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class DeleteReportColumnCommand : DbCommandBase<ReportColumn>
    {
        private readonly ReportColumn _payload;
        private readonly AdministrationDbContext _context;

        public DeleteReportColumnCommand(
            AdministrationDbContext context,
            ReportColumn payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<ReportColumn>> PerformCommandAsync()
        {
            var deletedEntity = _context.ReportColumns.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ReportColumn>.Error(Resource.GetString(CoreResource.DeleteEntityError, "report-column"));

            return DbResult<ReportColumn>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
