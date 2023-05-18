using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ITimesheetOverdueSettingQuery :
        IDbQuery2<SettingDto, TimesheetOverdueSettingCriteria>
    { }

    public class TimesheetOverdueSettingQuery :
        DbQueryBase2<SettingDto, TimesheetOverdueSettingCriteria>,
        ITimesheetOverdueSettingQuery
    {
        public TimesheetOverdueSettingQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SettingDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var coreSettting = context.CoreSettings.AsNoTracking()
                .Where(cs => cs.Code.Equals(SettingConstants.CompanyTimesheetOverdueDuration));

            var overdueCoreSettingId = coreSettting
                .Select(cs => cs.Id);

            // Check User Setting
            var userSettingQuery = context.UserSettings.AsNoTracking()
                .Include(us => us.CoreSetting)
                .Where(us => us.UserId == _criteria.UserId && overdueCoreSettingId.Contains(us.CoreSettingId));

            if (userSettingQuery.Any())
            {
                return userSettingQuery.Select(setting => new SettingDto
                {
                    Id = setting.Id,
                    Code = setting.CoreSetting.Code,
                    Name = setting.CoreSetting.Name,
                    Type = setting.CoreSetting.Type,
                    Description = setting.CoreSetting.Description,
                    Value = setting.Value
                });
            }

            // Check Company Setting
            var companySettingQuery = context.CompanySettings.AsNoTracking()
                .Include(cs => cs.CoreSetting)
                .Where(cs => cs.CompanyId == _criteria.CompanyId && overdueCoreSettingId.Contains(cs.CoreSettingId));

            if (companySettingQuery.Any())
            {
                return companySettingQuery.Select(setting => new SettingDto
                {
                    Id = setting.Id,
                    Code = setting.CoreSetting.Code,
                    Name = setting.CoreSetting.Name,
                    Type = setting.CoreSetting.Type,
                    Description = setting.CoreSetting.Description,
                    Value = setting.Value
                });
            }

            // Output Default Core Setting
            return coreSettting.Select(setting => new SettingDto
            {
                Id = setting.Id,
                Code = setting.Code,
                Name = setting.Name,
                Type = setting.Type,
                Description = setting.Description,
                Value = setting.DefaultValue
            });
        }
    }

    public class TimesheetOverdueSettingCriteria : BaseFilterCriteria
    {
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
    }
}
