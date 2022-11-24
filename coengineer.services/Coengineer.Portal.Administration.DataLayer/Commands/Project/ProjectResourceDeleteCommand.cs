using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectResourceDeleteCommand :
        IDbCommand2<ProjectResourceDeleteCommandModel>
    { }

    public class ProjectResourceDeleteCommand :
        DbCommandBase2<ProjectResourceDeleteCommandModel>,
        IProjectResourceDeleteCommand
    {
        private ProjectResource _project;

        public ProjectResourceDeleteCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as AdministrationDbContext);

            await Task.Run(() =>
            {
                DbContext.Remove(_project);
            });
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            var IsProjectExist = context.Projects.Any(project => project.Id.Equals(_cmd.ProjectId));

            _project = context.ProjectResources
                .SingleOrDefault(p => p.Id == _cmd.ProjectResourceId);

            return _project != null && IsProjectExist &&
                !_cmd.ProjectResourceId.Equals(Guid.Empty);
        }
    }

    public class ProjectResourceDeleteCommandModel
    {
        public Guid ProjectResourceId { get; set; }

        public Guid ProjectId { get; set; }
    }
}
