using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCompaniesQuery : DbQueryCollectionBase<Company>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<CompaniesCriteria> _request;
        private readonly CompaniesCriteria _criteria;

        public GetCompaniesQuery(
            AdministrationDbContext context,
            DbRequest<CompaniesCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = _request?.Criteria ?? new CompaniesCriteria();
        }

        protected override async Task<IQueryable<Company>> PerformQueryAsync()
        {
            var query = _context.Companies
                .ConditionalInclude(() => _criteria.IncludeSettings,
                    company => company.CompanySettingCategories,
                    companySettingCategory => companySettingCategory.SettingCategory,
                    settingCategory => settingCategory.Settings)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    company => company.Id.Equals(_criteria.Id.Value))
                
                .AsNoTracking();

            if (_criteria.SortSettings)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<Company, CompanySettingCategory>(
                            SortOrder.Ascending,
                            entity => entity.CompanySettingCategories,
                            property => property.SettingCategory.DisplayOrder));

                query = query
                    .AsEnumerable()
                    .Select(company =>
                    {
                        company.CompanySettingCategories = company.CompanySettingCategories.Select(companySettingCategory =>
                        {
                            companySettingCategory.SettingCategory.Settings = companySettingCategory.SettingCategory.Settings
                                .AsQueryable()
                                .IncludeOrderByCollection(
                                    new OrderByCollection<Setting>(
                                        SortOrder.Ascending,
                                        property => property.DisplayOrder));

                            return companySettingCategory;
                        });

                        return company;
                    })
                    .AsQueryable();
            }

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
