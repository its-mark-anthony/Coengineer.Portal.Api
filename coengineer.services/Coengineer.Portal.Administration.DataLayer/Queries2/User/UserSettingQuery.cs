using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserSettingQuery :
        IDbQuery2<SettingCategoryDto, UserCoreSettingCriteria>
    { }

    public class UserSettingQuery :
        DbQueryBase2<SettingCategoryDto, UserCoreSettingCriteria>,
        IUserSettingQuery
    {

        public UserSettingQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SettingCategoryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var companySettings = context.UserSettings
                .Include(entity => entity.CoreSetting)
                    .ThenInclude(coreSetting => coreSetting.CoreSettingCategory)
                .Where(entity => entity.CoreSetting.CoreSettingCategory.EntityType == EntityType.User
                                 && entity.UserId == _criteria.UserId)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.CoreSettingId.HasValue,
                    entity => entity.CoreSettingId.Equals(_criteria.CoreSettingId.Value))
                .AsNoTracking()
                .AsEnumerable();

            var query = context.CoreSettings
                .Include(coreSetting => coreSetting.CoreSettingCategory)
                .Where(coreSetting => coreSetting.CoreSettingCategory.EntityType == EntityType.User)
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

    public class UserCoreSettingCriteria : BaseFilterCriteria
    {
        public Guid UserId { get; set; }

        public Guid? CoreSettingId { get; set; }
    }
}
