using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ITagCreateCommand :
        IDbCommand2<TagCreateCommandModel, Tag>
    { }

    public class TagCreateCommand :
        DbCommandBase2<TagCreateCommandModel, Tag>,
        ITagCreateCommand
    {
        private Tag _createEntityRef;

        public TagCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as EngineeringDbContext);

            _createEntityRef = new Tag()
            {
                AssetName = _cmd.AssetName,
                AssetDescription = _cmd.AssetDescription
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var tag = context.Tags
                .Where(p => p.AssetName == _cmd.AssetName)
                .ToList();

            return !(!tag.IsNullOrEmpty() || tag.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.AssetName));
        }
    }

    public class TagCreateCommandModel
    {
        public string AssetName { get; set; }
        public string AssetDescription { get; set; }
    }
}
