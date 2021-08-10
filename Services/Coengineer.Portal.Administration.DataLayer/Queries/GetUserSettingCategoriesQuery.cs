using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserSettingCategoriesQuery : DbQueryBase<UserSettingCategory, UserSettingCategoriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUserSettingCategoriesQuery(
            AdministrationDbContext context,
            Request<UserSettingCategoriesCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<UserSettingCategory>> PerformQueryAsync()
        {
            var entities = _context.UserSettingCategories
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(Criteria.UserId.Value))
                .ConditionalWhere(() => Criteria.CoreSettingId.HasValue,
                    entity => entity.CoreSettingId.Equals(Criteria.CoreSettingId.Value))

                .WherePropertyExists(Criteria.Ids,
                    (source => source.Id, targetId => targetId));

            return await Task.Run(() => entities);
        }
    }
}
