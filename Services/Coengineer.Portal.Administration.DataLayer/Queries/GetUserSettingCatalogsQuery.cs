using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserSettingCatalogsQuery : DbQueryCollectionBase<SettingCategory>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<UserSettingsCriteria> _request;
        private readonly UserSettingsCriteria _criteria;

        public GetUserSettingCatalogsQuery(
            AdministrationDbContext context,
            DbRequest<UserSettingsCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = _request?.Criteria ?? new UserSettingsCriteria();
        }

        protected async override Task<IQueryable<SettingCategory>> PerformQueryAsync()
        {
            var userSettingCategories = _context.UserSettingCategories
                .Include(userSettingCategory => userSettingCategory.SettingCategory)
                    .ThenInclude(settingCategory => settingCategory.Settings)

                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    userSettingCategory => userSettingCategory.UserId == _criteria.UserId.Value);

            var settingCategories = userSettingCategories.Select(a => a.SettingCategory);
            if (_criteria.SortSettings)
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

            return await FilterEntitiesAsync(settingCategories, _request);
        }
    }
}
