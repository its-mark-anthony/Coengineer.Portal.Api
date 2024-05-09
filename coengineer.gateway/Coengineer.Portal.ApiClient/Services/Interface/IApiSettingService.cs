using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiSettingService : IApiClientBase
    {
        #region User Setting
        /// <summary>
        /// Gets the user settings
        /// </summary>
        Task<Response<SettingUserDto>> GetUserSettingAsync();
        /// <summary>
        /// Create/Save the User settings
        /// </summary>
        /// <param name="payload">User Settings Reference</param>
        Task<Response<IdResponseDto>> PatchUserSettingAsync(SettingUserPatchDto payload);
        #endregion

        #region Company Setting 
        /// <summary>
        /// Gets the company settings
        /// </summary>
        Task<Response<SettingCompanyDto>> GetCompanySettingAsync();
        /// <summary>
        /// Create/Save the Comapny settings
        /// </summary>
        /// <param name="payload">User Settings Reference</param>
        Task<Response<IdResponseDto>> PatchCompanySettingAsync(SettingCompanyPatchDto payload);
        #endregion

        #region Company Setting Logo
        /// <summary>
        /// Get the company setting logo
        /// </summary>
        Task<Response<AttachmentDto>> GetCompanySettingLogoAsync();
        /// <summary>
        /// Create/Save the company setting logo
        /// </summary>
        Task<Response<IdResponseDto>> UploadCompanySettingLogoAsync(AttachmentRequestDto payload);
        /// <summary>
        /// Remove the company setting logo
        /// </summary>
        Task<Response<IdResponseDto>> RemoveCompanySettingLogoAsync();
        #endregion
    }
}
