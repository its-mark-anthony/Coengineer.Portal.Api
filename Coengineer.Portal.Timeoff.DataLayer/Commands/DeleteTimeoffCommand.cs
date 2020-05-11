using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class DeleteTimeoffCommand : DbCommandBase<Timeoff>
    {
        private readonly Timeoff _payload;
        private readonly TimeoffDbContext _context;

        public DeleteTimeoffCommand(Timeoff payload, TimeoffDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Timeoff>> PerformCommandAsync()
        {
            var deletedEntity = _context.Timeoffs.Remove(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Timeoff>.Error(Resource.GetString(TimeoffResource.TimeoffDeletionError));

            return DbResult<Timeoff>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation here
            return true;
        }
    }
}
