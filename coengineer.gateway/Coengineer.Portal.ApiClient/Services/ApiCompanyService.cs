using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiCompanyService(
        HttpClient httpClient,
        IServiceProvider serviceProvider,
        IApiClientConfig apiConfig,

        IReportGenerateDirector reportGenerateDirector)
        : ApiClientBase(
            apiConfig.AdministrationUrl,
            ApiConstants.ApiRouteCompanies,
            httpClient,
            serviceProvider), IApiCompanyService
    {
        private readonly IReportGenerateDirector reportGenerateDirector = reportGenerateDirector;

        public async Task<Response<List<HolidayDto>>> GetHolidaysAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/holidays";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<HolidayDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<HolidayDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<HolidayDto>(exception.Message);
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> GetSettingsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/settings";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/settings/{settingId}";
                var apiResponse = await ApiHttpClient().PutAsync(apiEndPoint, SerializeRequestPayload(payload));

                return apiResponse.IsSuccessStatusCode ?
                await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }

        #region Company Management
        public async Task<Response<CompanySettingGeneralDto>> GetCompanySettingGeneralAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/general";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<CompanySettingGeneralDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<CompanySettingGeneralDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<CompanySettingGeneralDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchCompanySettingGeneralAsync(Guid id, CompanySettingGeneralPatchDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/general";
                var apiResponse = await ApiHttpClient().PatchAsync(apiEndPoint, SerializeRequestPayload(payload));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<IdResponseDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<CompanySettingThemeDto>> GetCompanySettingThemeAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/theme";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<CompanySettingThemeDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<CompanySettingThemeDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<CompanySettingThemeDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchCompanySettingThemeAsync(Guid id, CompanySettingThemePatchDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/theme";
                var apiResponse = await ApiHttpClient().PatchAsync(apiEndPoint, SerializeRequestPayload(payload));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<IdResponseDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> GetCompanyThemeDocumentPreviewAsync(Guid id)
        {
            try
            {
                var reportDetails = new ReportDetailsDto()
                {
                    EntityType = EntityType.Invoice,
                };
                var reportGenerateRequest = new ReportGenerateRequestDto()
                {
                    FilterRequest = default
                };

                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(ServiceProvider, reportDetails, reportGenerateRequest)
                    .GetReportGenerateFactory();

                reportGenerateDirector.SetReportGenerate(reportGenerate);
                var procurementPdf = await reportGenerateDirector.GeneratePdfDocumentPreviewAsync();

                return Response<AttachmentDto>.Success(new AttachmentDto()
                {
                    EntityId = id,
                    EntityType = AttachmentEntityType.Invoice,
                    Content = (procurementPdf.Content != null && procurementPdf.Content.Length > 0) ?
                        Convert.ToBase64String(procurementPdf.Content) : null,
                    SavedFileName = procurementPdf.FileName,
                    FileName = procurementPdf.FileName,
                });
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }
        #endregion

        #region Company Setting Logo
        /// <inheritdoc/>
        public async Task<Response<AttachmentDto>> GetCompanySettingLogoAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/logo";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<AttachmentDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> UploadCompanySettingLogoAsync(Guid id, AttachmentRequestDto payload)
        {
            try
            {
                var route = $"/{ApiRoute}/{id}/logo";
                var response = await ApiHttpClient().PostAsync(route, SerializeRequestPayload(payload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SaveEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> RemoveCompanySettingLogoAsync(Guid id)
        {
            try
            {
                var route = $"/{ApiRoute}/{id}/logo";
                var response = await ApiHttpClient().DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
        #endregion

        #region Company Clients
        /// <inheritdoc/>
        public async Task<Response<List<ClientDto>>> GetCompanyClientsAsync(Guid id, ClientsCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/clients{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ClientDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ClientDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ClientDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<ClientDto>> GetCompanyClientAsync(Guid id, Guid clientId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/clients/{clientId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<ClientDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> CreateCompanyClientAsync(Guid id, ClientCreateDto payload)
        {

            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/clients";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> UpdateCompanyClientAsync(Guid id, Guid clientId, ClientUpdateDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/clients/{clientId}";
                var apiResponse = await ApiHttpClient().PutAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> DeleteCompanyClientAsync(Guid id, Guid clientId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/clients/{clientId}";
                var apiResponse = await ApiHttpClient().DeleteAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
        #endregion
    }
}
