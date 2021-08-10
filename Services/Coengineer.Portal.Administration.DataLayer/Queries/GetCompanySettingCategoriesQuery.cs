using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCompanySettingCategoriesQuery : DbQueryBase<CompanySettingCategory, CompanySettingCategoriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetCompanySettingCategoriesQuery(
            AdministrationDbContext context,
            Request<CompanySettingCategoriesCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<CompanySettingCategory>> PerformQueryAsync()
        {
            var entities = _context.CompanySettingCategories
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.CompanyId.HasValue,
                    entity => entity.CompanyId.Equals(Criteria.CompanyId.Value))
                .ConditionalWhere(() => Criteria.CoreSettingId.HasValue,
                    entity => entity.CoreSettingId.Equals(Criteria.CoreSettingId.Value))

                .WherePropertyExists(Criteria.Ids,
                    (source => source.Id, targetId => targetId));

            return await Task.Run(() => entities);
        }
    }
}
