using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ICompanySettingQuery :
        IDbQuery2<SettingCategoryDto, CompanyCoreSettingListCriteria>
    { }

    public class CompanySettingQuery :
        DbQueryBase2<SettingCategoryDto, CompanyCoreSettingListCriteria>,
        ICompanySettingQuery
    {

        public CompanySettingQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SettingCategoryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var companySettings = context.CompanySettings
                .Include(entity => entity.CoreSetting)
                    .ThenInclude(coreSetting => coreSetting.CoreSettingCategory)
                .Where(entity => entity.CoreSetting.CoreSettingCategory.EntityType == EntityType.Company
                                 && entity.CompanyId == _criteria.CompanyId)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.CoreSettingId.HasValue,
                    entity => entity.CoreSettingId.Equals(_criteria.CoreSettingId.Value))
                .AsNoTracking();

            var query = context.CoreSettingCategories
                .Include(category => category.CoreSettings)
                .Where(category => category.EntityType == EntityType.Company)
                .AsNoTracking();

            return query
                .Select(entity => new SettingCategoryDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Description = entity.Description,
                    Settings = entity.CoreSettings.Select(coreSetting => new SettingDto
                    {
                        Id = coreSetting.Id,
                        Code = coreSetting.Code,
                        Name = coreSetting.Name,
                        Type = coreSetting.Type,
                        Description = coreSetting.Description,
                        Value = companySettings.Any(setting => setting.CoreSettingId.Equals(coreSetting.Id)) ?
                            companySettings.FirstOrDefault(setting => setting.CoreSettingId.Equals(coreSetting.Id)).Value
                            : coreSetting.DefaultValue
                    }),
                });
        }
    }

    public class CompanyCoreSettingListCriteria : BaseFilterCriteria
    {
        public Guid CompanyId { get; set; }

        public Guid? CoreSettingId { get; set; }
    }
}
