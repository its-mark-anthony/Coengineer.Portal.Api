using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class UpdateTimeoffCommand : DbCommandBase<Timeoff>
    {
        private readonly Timeoff _payload;
        private readonly TimeoffDbContext _context;

        public UpdateTimeoffCommand(TimeoffDbContext context, Timeoff payload)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Timeoff>> PerformCommandAsync()
        {
            var updatedProject = _context.Timeoffs.Update(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Timeoff>.Error(Resource.GetString(TimeoffResource.TimeoffUpdateError));

            return DbResult<Timeoff>.Success(updatedProject.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation of data once confirmed
            return true;
        }
    }
}
