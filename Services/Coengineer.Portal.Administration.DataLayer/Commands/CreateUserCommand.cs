using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CreateUserCommand : DbCommandBase<User>
    {
        private readonly User _payload;
        private readonly AdministrationDbContext _context;

        public CreateUserCommand(AdministrationDbContext context, User payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<User>> PerformCommandAsync()
        {
            var addResult = await _context.Users.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<User>.Error(Resource.GetString(AdministrationResource.UserCreationError));

            return DbResult<User>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
