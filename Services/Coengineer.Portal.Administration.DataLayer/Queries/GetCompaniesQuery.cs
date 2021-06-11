using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetCompaniesQuery : DbQueryBase<Company, CompaniesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetCompaniesQuery(
            AdministrationDbContext context,
            Request<CompaniesCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Company>> PerformQueryAsync()
        {
            var query = _context.Companies
                .ConditionalInclude(() => Criteria.IncludeSettings,
                    company => company.CompanySettingCategories,
                    companySettingCategory => companySettingCategory.SettingCategory,
                    settingCategory => settingCategory.Settings)

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    company => company.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    company => Criteria.Ids.Contains(company.Id))
                
                .AsNoTracking();

            if (Criteria.SortSettings)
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
                                        property => property.DisplayOrder))
                                .ToHashSet();

                            return companySettingCategory;
                        })
                        .ToHashSet();

                        return company;
                    })
                    .AsQueryable();
            }

            return await Task.Run(() => query);
        }
    }
}
