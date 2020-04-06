using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.User.DataLayer
{
    public class UpdateUserCommand : DbCommandBase<User>
    {
        private readonly Guid _payloadId;
        private readonly User _payload;
        private readonly IMapper _mapper;
        private readonly UsersDbContext _context;

        public UpdateUserCommand(Guid payloadId, User payload, IMapper mapper, UsersDbContext context)
        {
            _payloadId = payloadId;
            _payload = payload;
            _mapper = mapper;
            _context = context;
        }

        protected async override Task<DbResult<User>> PerformCommandAsync()
        {
            var userForUpdate = _context.Users.FirstOrDefault(user => !user.IsDeleted && user.Id == _payloadId);
            userForUpdate = _mapper.Map<User>(_payload);

            var updateResult = _context.Users.Update(userForUpdate);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<User>.Error(Resources.UserUpdateError);

            return DbResult<User>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
