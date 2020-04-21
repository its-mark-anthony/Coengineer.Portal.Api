using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class DeleteProjectCommand : DbCommandBase<Project>
    {
        private readonly Project _payload;
        private readonly ProjectDbContext _context;

        public DeleteProjectCommand(Project payload, ProjectDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Project>> PerformCommandAsync()
        {
            _context.Entry(_payload).Property(property => property.IsDeleted).IsModified = true;
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Project>.Error(Resources.ProjectDeletionError);

            return DbResult<Project>.Success(_payload, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation here
            return true;
        }
    }
}
