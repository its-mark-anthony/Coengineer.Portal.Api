using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCoreSettingCategoriesQuery : DbQueryBase<CoreSettingCategory, CoreSettingsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetCoreSettingCategoriesQuery(
            AdministrationDbContext context,
            Request<CoreSettingsCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<CoreSettingCategory>> PerformQueryAsync()
        {
            var entities = _context.CoreSettingCategories
                .Include(entity => entity.CoreSettings)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.EntityType.HasValue,
                    entity => entity.EntityType.Equals(Criteria.EntityType.Value))
                .WherePropertyExists(Criteria.Ids,
                    (source => source.Id, targetId => targetId));

            entities = entities
                .IncludeOrderByCollection(
                    new OrderByCollection<CoreSettingCategory>(
                        SortOrder.Ascending,
                        property => property.DisplayOrder))
                .IncludeOrderByCollection(
                    new OrderByCollection<CoreSettingCategory, CoreSetting>(
                        SortOrder.Ascending,
                        entity => entity.CoreSettings,
                        property => property.DisplayOrder));

            return await Task.Run(() => entities);
        }
    }
}
