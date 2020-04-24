using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class DeleteTaskCommand : DbCommandBase<Task>
    {
        private readonly Task _payload;
        private readonly ProjectDbContext _context;

        public DeleteTaskCommand(Task payload, ProjectDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Task>> PerformCommandAsync()
        {
            var deletedEntity = _context.Tasks.Remove(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Task>.Error(Resources.TaskDeletionError);

            return DbResult<Task>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation here
            return true;
        }
    }
}
