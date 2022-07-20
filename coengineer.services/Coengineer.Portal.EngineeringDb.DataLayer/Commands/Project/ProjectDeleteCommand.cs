using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IProjectDeleteCommand : 
        IDbCommand2<ProjectDeleteCommandModel> { }

    public class ProjectDeleteCommand : 
        DbCommandBase2<ProjectDeleteCommandModel>,
        IProjectDeleteCommand
    {
        private Project _project;

        public ProjectDeleteCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            // Soft delete of project.
            _project.IsDeleted = true;
            await Task.Run(() => { DbContext.Update(_project); });
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);
            _project = context.Projects
                .SingleOrDefault(project => project.Id == _cmd.ProjectId);

            return !Equals(_project, null) &&
                !Equals(_cmd.ProjectId, Guid.Empty);
        }
    }

    public class ProjectDeleteCommandModel
    { 
        public Guid ProjectId { get; set; }
    }
}
