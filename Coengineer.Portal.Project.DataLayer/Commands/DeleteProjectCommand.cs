using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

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
            var deletedEntity = _context.Projects.Remove(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Project>.Error(Resource.GetString(ProjectResource.ProjectDeletionError));

            return DbResult<Project>.Success(deletedEntity.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation here
            return true;
        }
    }
}
