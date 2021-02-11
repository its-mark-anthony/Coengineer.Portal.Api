using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCompanySettingCatalogsQuery : DbQueryCollectionBase<SettingCategory>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<CompanySettingsCriteria> _request;
        private readonly CompanySettingsCriteria _criteria;

        public GetCompanySettingCatalogsQuery(
            AdministrationDbContext context,
            DbRequest<CompanySettingsCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = _request?.Criteria ?? new CompanySettingsCriteria();
        }

        protected async override Task<IQueryable<SettingCategory>> PerformQueryAsync()
        {
            var companySettingCategories = _context.CompanySettingCategories
                .Include(companySettingCategory => companySettingCategory.SettingCategory)
                    .ThenInclude(settingCategory => settingCategory.Settings)

                .ConditionalWhere(() => _criteria.CompanyId.HasValue,
                    companySettingCategory => companySettingCategory.CompanyId == _criteria.CompanyId.Value);

            var settingCategories = companySettingCategories.Select(a => a.SettingCategory);
            if (_criteria.SortSettings)
            {
                settingCategories = settingCategories
                    .IncludeOrderByCollection(
                        new OrderByCollection<SettingCategory>(
                            SortOrder.Ascending,
                            property => property.DisplayOrder))
                    .IncludeOrderByCollection(
                        new OrderByCollection<SettingCategory, Setting>(
                            SortOrder.Ascending,
                            entity => entity.Settings,
                            property => property.DisplayOrder));
            }

            return await FilterEntitiesAsync(settingCategories, _request);
        }
    }
}
