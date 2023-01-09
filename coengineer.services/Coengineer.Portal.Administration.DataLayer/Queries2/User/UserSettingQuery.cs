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
            var userSettingQuery = context.UserSettings
                .Include(entity => entity.CoreSetting)
                    .ThenInclude(coreSetting => coreSetting.CoreSettingCategory)
                .Where(entity => entity.CoreSetting.CoreSettingCategory.EntityType == EntityType.User
                                 && entity.UserId == _criteria.UserId)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.CoreSettingId.HasValue,
                    entity => entity.CoreSettingId.Equals(_criteria.CoreSettingId.Value))
                .AsNoTracking();

            var query = context.CoreSettingCategories
                .Include(category => category.CoreSettings)
                .Where(category => category.EntityType == EntityType.User)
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
                        Value = userSettingQuery.Any(setting => setting.CoreSettingId.Equals(coreSetting.Id)) ?
                            userSettingQuery.FirstOrDefault(setting => setting.CoreSettingId.Equals(coreSetting.Id)).Value
                            : coreSetting.DefaultValue
                    }),
                });
        }
    }

    public class UserCoreSettingCriteria : BaseFilterCriteria
    {
        public Guid UserId { get; set; }

        public Guid? CoreSettingId { get; set; }
    }
}
