using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IProjectUpdateCommand :
        IDbCommand2<ProjectUpdateCommandModel, IdResponseDto>
    { }

    public class ProjectUdpateCommand :
        DbCommandBase2<ProjectUpdateCommandModel, IdResponseDto>,
        IProjectUpdateCommand
    {
        private Project _project;

        public ProjectUdpateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {

            _project.Name = _cmd.Name;
            _project.Description = _cmd.Description;

            await Task.Run(() => { DbContext.Update(_project); });

            _result.Id = _project.Id;
        }

        protected override bool ValidateModel()
        {
            var context = DbContext as EngineeringDbContext;
            _project = context.Projects
                .SingleOrDefault(project => project.Id == _cmd.ProjectId);

            return _project != null && !string.IsNullOrWhiteSpace(_cmd.Name);
        }
    }

    public class ProjectUpdateCommandModel
    {
        public Guid ProjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
