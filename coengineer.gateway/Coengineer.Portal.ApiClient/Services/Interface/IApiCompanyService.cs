using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiCompanyService : IApiClientBase
    {
        Task<Response<List<HolidayDto>>> GetHolidaysAsync(
            Guid id);

        Task<Response<List<SettingCategoryDto>>> GetSettingsAsync();

        Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload);

        #region Company Management
        /// <summary>
        /// Get company theming general settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Company Setting on General</returns>
        Task<Response<CompanySettingGeneralDto>> GetCompanySettingGeneralAsync(Guid id);

        /// <summary>
        /// Patch company general settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Patch payload</param>
        /// <returns>Company Id</returns>
        Task<Response<IdResponseDto>> PatchCompanySettingGeneralAsync(Guid id, CompanySettingGeneralPatchDto payload);

        /// <summary>
        /// Get company theming settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Company Setting on Theme</returns>
        Task<Response<CompanySettingThemeDto>> GetCompanySettingThemeAsync(Guid id);

        /// <summary>
        /// Patch company theme settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Patch payload</param>
        /// <returns>Company Id</returns>
        Task<Response<IdResponseDto>> PatchCompanySettingThemeAsync(Guid id, CompanySettingThemePatchDto payload);

        /// <summary>
        /// Get company document preview based on theme settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Document Preview</returns>
        Task<Response<AttachmentDto>> GetCompanyThemeDocumentPreviewAsync(Guid id);
        #endregion

        #region Company Setting Logo
        /// <summary>
        /// Get the company setting logo
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Attachment data of the company logo</returns>
        Task<Response<AttachmentDto>> GetCompanySettingLogoAsync(Guid id);

        /// <summary>
        /// Create/Save the company setting logo
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Attachment request payload</param>
        /// <returns>Attachment id of the logo uploaded.</returns>
        Task<Response<IdResponseDto>> UploadCompanySettingLogoAsync(Guid id, AttachmentRequestDto payload);

        /// <summary>
        /// Remove the company setting logo
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Attachment id of the logo removed.</returns>
        Task<Response<IdResponseDto>> RemoveCompanySettingLogoAsync(Guid id);
        #endregion

        #region Company Clients
        /// <summary>
        /// Get company clients
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="criteria">Search criteria.</param>
        /// <returns>List of company clients.</returns>
        Task<Response<List<ClientDto>>> GetCompanyClientsAsync(Guid id, ClientsCriteriaDto criteria);

        /// <summary>
        /// Get company client by id
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="clientId">Id of the client.</param>
        /// <returns>Company client details.</returns>
        Task<Response<ClientDto>> GetCompanyClientAsync(Guid id, Guid clientId);

        /// <summary>
        /// Create company client
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Entity create payload.</param>
        /// <returns>Id of the created entity.</returns>
        Task<Response<IdResponseDto>> CreateCompanyClientAsync(Guid id, ClientCreateDto payload);

        /// <summary>
        /// Update company client
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="clientId">Id of the entity to be updated.</param>
        /// <param name="payload">Entity update payload.</param>
        /// <returns>Id of the updated entity.</returns>
        Task<Response<IdResponseDto>> UpdateCompanyClientAsync(Guid id, Guid clientId, ClientUpdateDto payload);

        /// <summary>
        /// Delete company client
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="clientId">Id of the entity to be deleted.</param>
        /// <returns>Id of the deleted entity.</returns>
        Task<Response<IdResponseDto>> DeleteCompanyClientAsync(Guid id, Guid clientId);
        #endregion
    }
}
