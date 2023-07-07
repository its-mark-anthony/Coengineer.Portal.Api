using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ISettingCompanyQuery :
        IDbQuery2<SettingCompanyDto, GeneralSettingCompanyCriteria>
    { }

    public class SettingCompanyQuery :
        DbQueryBase2<SettingCompanyDto, GeneralSettingCompanyCriteria>,
        ISettingCompanyQuery
    {
        public SettingCompanyQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SettingCompanyDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.SettingCompanies.AsNoTracking()
                .Include(gs => gs.Company)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    gs => gs.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.CompanyId.HasValue,
                    gs => gs.CompanyId.Equals(_criteria.CompanyId.Value))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.Key),
                        _criteria.Key, sc => sc.Key));

            return query.Select(company => new SettingCompanyDto()
            {
                Id = company.Id,
                Key = company.Key,
                Value = company.Value != null ?
                    company.Value.ToString().DeserializeEntity<SettingCompanyRefDto>() :
                    SettingCompanyRefDto.Default
            });
        }
    }

    public class GeneralSettingCompanyCriteria : BaseCriteria
    {
        public Guid? CompanyId { get; set; }
        public string Key { get; set; }
    }
}
