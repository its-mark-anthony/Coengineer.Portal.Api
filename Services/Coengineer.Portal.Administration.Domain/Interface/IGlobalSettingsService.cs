using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IGlobalSettingsService
        : IEntityServiceBase<
            AdministrationDbContext,
            GeneralSetting,
            GeneralSettingsDto,
            GeneralSettingsDto,
            GeneralSettingsCreateDto,
            GeneralSettingsUpdateDto,
            GeneralSettingsCriteria>
    {
        Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync();
    }
}
