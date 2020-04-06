using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class CreateUserCommand : DbCommandBase<User>
    {
        private readonly User _payload;
        private readonly UsersDbContext _context;

        public CreateUserCommand(User payload, UsersDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<User>> PerformCommandAsync()
        {
            var addResult = await _context.Users.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<User>.Error(Resources.UserCreationError);

            return DbResult<User>.Success(addResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
