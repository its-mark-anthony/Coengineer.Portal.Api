using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetGeneralSettingsQuery : DbQueryCollectionBase<GeneralSetting>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<GeneralSettingsCriteria> _request;
        private readonly GeneralSettingsCriteria _criteria;

        public GetGeneralSettingsQuery(
            AdministrationDbContext context,
            DbRequest<GeneralSettingsCriteria> dbRequest = null)
        {
            _context = context;
            _request = dbRequest;
            _criteria = _request?.Criteria ?? new GeneralSettingsCriteria();
        }

        protected override async Task<IQueryable<GeneralSetting>> PerformQueryAsync()
        {
            var query = _context.GeneralSettings
                .ConditionalInclude(() => _criteria.IncludeOptions,
                    setting => setting.SettingOptions)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    setting => setting.Id.Equals(_criteria.Id.Value));

            if (_criteria.SortSettings)
            {
                query = query.IncludeOrderByCollection(
                    new OrderByCollection<GeneralSetting>(
                        SortOrder.Ascending,
                        entity => entity.DisplayOrder));
            }

            if (_criteria.SortOptions)
            {
                query = query.IncludeOrderByCollection(
                    new OrderByCollection<GeneralSetting, SettingOption>(
                        SortOrder.Ascending,
                        entity => entity.SettingOptions,
                        property => property.DisplayOrder));
            }

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
