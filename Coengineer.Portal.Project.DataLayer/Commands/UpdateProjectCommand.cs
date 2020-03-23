using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class UpdateProjectCommand : DbCommandBase<Project>
    {
        private readonly Guid _id;
        private readonly IMapper _mapper;
        private readonly Project _payload;
        private readonly ProjectsDbContext _context;

        public UpdateProjectCommand(Guid id, IMapper mapper, Project payload, ProjectsDbContext context)
        {
            _id = id;
            _mapper = mapper;
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Project>> PerformCommandAsync()
        {
            var projectForUpdate = _context.Projects.FirstOrDefault(project => project.Id == _id);
            projectForUpdate = _mapper.Map<Project>(_payload);

            var updatedProject = _context.Projects.Update(projectForUpdate);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Project>.Error(Resources.ProjectUpdateError);

            return DbResult<Project>.Success(updatedProject.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add validation of data once confirmed
            throw new NotImplementedException();
        }
    }
}
