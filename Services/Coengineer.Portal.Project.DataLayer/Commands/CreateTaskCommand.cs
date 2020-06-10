using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class CreateTaskCommand : DbCommandBase<Task>
    {
        private readonly Task _payload;
        private readonly ProjectDbContext _context;

        public CreateTaskCommand(ProjectDbContext context, Task payload)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Task>> PerformCommandAsync()
        {
            try
            {
                var createResult = await _context.Tasks.AddAsync(_payload);
                var resultStatus = await _context.SaveChangesAsync();
                if (resultStatus < 0)
                    return DbResult<Task>.Error(Resource.GetString(ProjectResource.TaskCreationError));

                return DbResult<Task>.Success(createResult.Entity, 1);
            }
            catch(System.Exception ex)
            {
                return DbResult<Task>.Error(ex.Message);
            }
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add the proper validations here
            return true;
        }
    }
}
