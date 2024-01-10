using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectUserFavoritesSaveCommand :
        IDbCommand2<ProjectUserFavoritesSaveCommandModel, IdResponseDto> { }

    public class ProjectUserFavoritesSaveCommand :
        DbCommandBase2<ProjectUserFavoritesSaveCommandModel, IdResponseDto>,
        IProjectUserFavoritesSaveCommand
    {
        private ProjectUserFavorites _entityReference;

        public ProjectUserFavoritesSaveCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _entityReference ??= new ProjectUserFavorites
            {
                UserId = _cmd.UserId,
                ProjectId = _cmd.ProjectId
            };

            await Task.Run(() =>
            {
                if (_entityReference.Id.Equals(Guid.Empty) && _cmd.IsStarred)
                    DbContext.Add(_entityReference);
                else if (_entityReference.Id != Guid.Empty && !_cmd.IsStarred)
                    DbContext.Remove(_entityReference);
            });
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _entityReference = context.ProjectUserFavorites
                .FirstOrDefault(entity => entity.ProjectId == _cmd.ProjectId &&
                    entity.UserId == _cmd.UserId);

            return !_cmd.ProjectId.Equals(Guid.Empty);
        }
    }

    public class ProjectUserFavoritesSaveCommandModel
    {
        public bool IsStarred { get; set; }
        public Guid UserId { get; set; }
        public Guid ProjectId { get; set; }
    }
}
