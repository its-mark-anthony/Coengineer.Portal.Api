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
                .AsNoTracking()
                .AsEnumerable();

            var query = context.CoreSettings
                .Include(coreSetting => coreSetting.CoreSettingCategory)
                .Where(coreSetting => coreSetting.CoreSettingCategory.EntityType == EntityType.Company)
                .AsNoTracking()
                .AsEnumerable();

            return query
                .GroupBy(coreSetting => coreSetting.CoreSettingCategoryId)
                .Select(group => new SettingCategoryDto
                {
                    Id = group.Key,
                    Name = group.FirstOrDefault().Name,
                    Description = group.FirstOrDefault().Description,
                    Settings = group.Select(coreSetting =>
                    new SettingDto
                    {
                        Id = coreSetting.Id,
                        Code = coreSetting.Code,
                        Name = coreSetting.Name,
                        Description = coreSetting.Description,
                        Value = companySettings?.FirstOrDefault(setting =>
                                    setting.CoreSettingId.Equals(coreSetting.Id))?.Value ?? coreSetting.DefaultValue
                    }),
                }).AsQueryable();
        }
    }

    public class CompanyCoreSettingListCriteria : BaseFilterCriteria
    {
        public Guid CompanyId { get; set; }

        public Guid? CoreSettingId { get; set; }
    }
}
