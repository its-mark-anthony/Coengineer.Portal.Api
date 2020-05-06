using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class UpdateTaskCommand : DbCommandBase<Task>
    {
        private readonly Task _payload;
        private readonly ProjectDbContext _context;

        public UpdateTaskCommand(Task payload, ProjectDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Task>> PerformCommandAsync()
        {
            var updatedEntity = _context.Tasks.Update(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Task>.Error(Resource.GetString(ProjectResource.TaskUpdateError));

            return DbResult<Task>.Success(updatedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation of data once confirmed
            return true;
        }
    }
}
