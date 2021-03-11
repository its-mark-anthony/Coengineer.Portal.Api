using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCompanySettingCatalogsQuery : DbQueryBase<SettingCategory, CompanySettingsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetCompanySettingCatalogsQuery(
            AdministrationDbContext context,
            DbRequest<CompanySettingsCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<SettingCategory>> PerformQueryAsync()
        {
            var companySettingCategories = _context.CompanySettingCategories
                .Include(companySettingCategory => companySettingCategory.SettingCategory)
                    .ThenInclude(settingCategory => settingCategory.Settings)

                .ConditionalWhere(() => Criteria.CompanyId.HasValue,
                    companySettingCategory => companySettingCategory.CompanyId == Criteria.CompanyId.Value);

            var settingCategories = companySettingCategories.Select(a => a.SettingCategory);
            if (Criteria.SortSettings)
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

            return await Task.Run(() => settingCategories);
        }
    }
}
