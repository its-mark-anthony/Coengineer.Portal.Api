using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ITagListQuery :
        IDbQuery2<TagDto, TagCriteria>
    { }

    public class TagListQuery :
        DbQueryBase2<TagDto, TagCriteria>,
        ITagListQuery
    {
        public TagListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<TagDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.Tags
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    system => system.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.AssetName),
                    (_criteria.AssetName, tag => tag.AssetName))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToTagDto(entity));
        }
    }

    public class TagCriteria : BaseFilterCriteria
    {
        public string AssetName { get; set; }
    }
}
