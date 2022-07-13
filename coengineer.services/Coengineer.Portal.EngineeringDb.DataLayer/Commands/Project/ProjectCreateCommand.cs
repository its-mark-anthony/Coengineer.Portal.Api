using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IProjectCreateCommand :
        IDbCommand2<ProjectCreateCommandModel, IdResponseDto>
    { }

    public class ProjectCreateCommand :
        DbCommandBase2<ProjectCreateCommandModel, IdResponseDto>,
        IProjectCreateCommand
    {
        private Project _createEntityRef;

        public ProjectCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Project()
            {
                Name = _cmd.Name,
                Description = _cmd.Description,
                Deleted = false
            };

            await DbContext.AddAsync(_createEntityRef);

            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = DbContext as EngineeringDbContext;
            var project = context.Projects
                .Where(p => p.Name == _cmd.Name)
                .ToList();

            return project.IsNullOrEmpty() && !string.IsNullOrWhiteSpace(_cmd.Name);
        }
    }

    public class ProjectCreateCommandModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
