using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class CreateTimeoffCommand : DbCommandBase<Timeoff>
    {
        private readonly Timeoff _payload;
        private readonly TimeoffDbContext _context;

        public CreateTimeoffCommand(Timeoff payload, TimeoffDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Timeoff>> PerformCommandAsync()
        {
            var createResult = await _context.Timeoffs.AddAsync(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Timeoff>.Error(Resource.GetString(TimeoffResource.TimeoffCreationError));

            return DbResult<Timeoff>.Success(createResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add the proper validations here
            return true;
        }
    }
}
