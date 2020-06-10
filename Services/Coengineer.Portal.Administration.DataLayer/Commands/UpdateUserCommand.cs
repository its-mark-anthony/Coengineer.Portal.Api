using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UpdateUserCommand : DbCommandBase<User>
    {
        private readonly User _payload;
        private readonly AdministrationDbContext _context;

        public UpdateUserCommand(AdministrationDbContext context, User payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<User>> PerformCommandAsync()
        {
            var updateResult = _context.Users.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<User>.Error(Resource.GetString(AdministrationResource.UserUpdateError));

            return DbResult<User>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
