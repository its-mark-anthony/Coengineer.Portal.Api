using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IGlobalSettingsService
        : IEntityServiceBase<
            AdministrationDbContext,
            GlobalSettings,
            GlobalSettingsDto,
            GlobalSettingsDto,
            GlobalSettingsCreateDto,
            GlobalSettingsUpdateDto,
            GlobalSettingsCriteria>
    {
        Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync();
    }
}
