using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class DeleteProjectCommand : DbCommandBase<Project>
    {
        private readonly Guid _id;
        private readonly ProjectsDbContext _context;

        public DeleteProjectCommand(Guid id, ProjectsDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<DbResult<Project>> PerformCommandAsync()
        {
            var projectForDeletion = _context.Projects.FirstOrDefault(project => project.Id == _id);
            projectForDeletion.IsDeleted = true;
            var projectDeleted = _context.Projects.Update(projectForDeletion);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Project>.Error(Resources.ProjectDeletionError);

            return DbResult<Project>.Success(projectDeleted.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation here
            throw new NotImplementedException();
        }
    }
}
