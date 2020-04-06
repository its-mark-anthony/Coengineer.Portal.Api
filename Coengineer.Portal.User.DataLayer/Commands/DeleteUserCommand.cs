using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class DeleteUserCommand : DbCommandBase<User>
    {
        private readonly Guid _payloadId;
        private readonly UsersDbContext _context;

        public DeleteUserCommand(Guid payloadId, UsersDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<DbResult<User>> PerformCommandAsync()
        {
            var entityForDeletion = _context.Users.FirstOrDefaultAsync(user => !user.IsDeleted && user.Id == _payloadId);
            entityForDeletion.Result.IsDeleted = true;
            var resultEntity = _context.Users.Update(entityForDeletion.Result);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<User>.Error(Resources.UserDeletionError);

            return DbResult<User>.Success(resultEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
