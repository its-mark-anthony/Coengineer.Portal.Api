using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiGlobalSettingsService
        : IApiClientFactoryBase<GlobalSettingsDto,
            GlobalSettingsDto,
            GlobalSettingsCreateDto,
            GlobalSettingsUpdateDto,
            GlobalSettingsCriteria>
    {
        Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync();
    }
}
