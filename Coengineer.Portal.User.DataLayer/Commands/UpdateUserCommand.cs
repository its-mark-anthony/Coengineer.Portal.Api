using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class UpdateUserCommand : DbCommandBase<User>
    {
        private readonly User _payload;
        private readonly IMapper _mapper;
        private readonly UsersDbContext _context;

        public UpdateUserCommand(User payload, IMapper mapper, UsersDbContext context)
        {
            _payload = payload;
            _mapper = mapper;
            _context = context;
        }

        protected async override Task<DbResult<User>> PerformCommandAsync()
        {
            var updateResult = _context.Users.Update(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<User>.Error(Resource.GetString(UserResource.UserUpdateError));

            return DbResult<User>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
