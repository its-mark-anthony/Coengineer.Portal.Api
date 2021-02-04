using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiGlobalSettingsService
        : IApiClientFactoryBase<GeneralSettingsDto,
            GeneralSettingsDto,
            GeneralSettingsCreateDto,
            GeneralSettingsUpdateDto,
            GeneralSettingsCriteria>
    {
        Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync();
    }
}
