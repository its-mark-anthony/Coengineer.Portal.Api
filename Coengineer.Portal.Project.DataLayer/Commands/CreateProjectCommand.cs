using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Project.DataLayer
{
    public class CreateProjectCommand : DbCommandBase<Project>
    {
        private readonly Project _payload;
        private readonly ProjectsDbContext _context;

        public CreateProjectCommand(Project payload, ProjectsDbContext context)
        {
            _payload = payload;
            _context = context;
        }

        protected override async Task<DbResult<Project>> PerformCommandAsync()
        {
            var createResult = await _context.Projects.AddAsync(_payload);
            var resultStatus = await _context.SaveChangesAsync();
            if (resultStatus < 0)
                return DbResult<Project>.Error(Resources.ProjectCreationError);

            return DbResult<Project>.Success(createResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            // TODO (jedds): Add the proper validations here
            throw new NotImplementedException();
        }
    }
}
