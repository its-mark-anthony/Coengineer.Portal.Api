using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class DeleteUserCommand : DbCommandBase<User>
    {
        private readonly User _payload;
        private readonly UsersDbContext _context;

        public DeleteUserCommand(User payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<User>> PerformCommandAsync()
        {
            var deletedEntity = _context.Users.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<User>.Error(Resource.GetString(CoreResource.DatabaseIssue));

            return DbResult<User>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
