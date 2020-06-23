using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CreateReportCommand : DbCommandBase<Report>
    {
        private readonly Report _payload;
        private readonly AdministrationDbContext _context;

        public CreateReportCommand(
            AdministrationDbContext context,
            Report payload)
        {
            _context = context;
            _payload = payload;
        }

        protected async override Task<DbResult<Report>> PerformCommandAsync()
        {
            var addResult = await _context.Reports.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Report>.Error(Resource.GetString(CoreResource.CreateEntityError, "report"));

            return DbResult<Report>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
