using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class UpdateProjectCommand : DbCommandBase<Project>
    {
        private readonly Project _payload;
        private readonly ProjectDbContext _context;

        public UpdateProjectCommand(Project payload, ProjectDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Project>> PerformCommandAsync()
        {
            var updatedProject = _context.Projects.Update(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Project>.Error(Resource.GetString(ProjectResource.ProjectUpdateError));

            return DbResult<Project>.Success(updatedProject.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation of data once confirmed
            return true;
        }
    }
}
