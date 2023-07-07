using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ISettingUserQuery :
        IDbQuery2<SettingUserDto, SettingUserCriteria>
    { }

    public class SettingUserQuery :
        DbQueryBase2<SettingUserDto, SettingUserCriteria>,
        ISettingUserQuery
    {
        public SettingUserQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SettingUserDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.SettingUsers.AsNoTracking()
                .Include(gs => gs.User)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    gs => gs.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    gs => gs.UserId.Equals(_criteria.UserId.Value))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.Key),
                        _criteria.Key, sc => sc.Key));

            return query.Select(company => new SettingUserDto()
            {
                Id = company.Id,
                Key = company.Key,
                Value = company.Value != null ?
                    company.Value.ToString().DeserializeEntity<SettingUserRefDto>() :
                    SettingUserRefDto.Default
            });
        }
    }

    public class SettingUserCriteria : BaseCriteria
    {
        public Guid? UserId { get; set; }
        public string Key { get; set; }
    }
}
