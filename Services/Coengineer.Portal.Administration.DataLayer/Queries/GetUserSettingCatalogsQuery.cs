using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserSettingCatalogsQuery : DbQueryBase<SettingCategory, UserSettingsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUserSettingCatalogsQuery(
            AdministrationDbContext context,
            DbRequest<UserSettingsCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<SettingCategory>> PerformQueryAsync()
        {
            var userSettingCategories = _context.UserSettingCategories
                .Include(userSettingCategory => userSettingCategory.SettingCategory)
                    .ThenInclude(settingCategory => settingCategory.Settings)

                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    userSettingCategory => userSettingCategory.UserId == Criteria.UserId.Value);

            var settingCategories = userSettingCategories.Select(a => a.SettingCategory);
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
