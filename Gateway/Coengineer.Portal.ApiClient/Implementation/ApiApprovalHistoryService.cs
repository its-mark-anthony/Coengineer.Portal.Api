using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiApprovalHistoryService : ApiClientFactoryBase<
        ApprovalHistoryDto,
        ApprovalHistoryDto,
        ApprovalHistoryCreateDto,
        ApprovalHistoryUpdateDto,
        ApprovalHistoriesCriteria>, IApiApprovalHistoryService
    {
        public ApiApprovalHistoryService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiApprovalHistoryService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteApprovalHistories)
        {

        }

        public async Task<ServiceEntityResponse<ApprovalHistoryStatisticsDto>> SearchApprovalStatisticsAsync(
            Guid approverId,
            ModuleCode moduleCode)
        {
            try
            {
                var criteria = new ApprovalHistoriesCriteria()
                {
                    ApproverId = approverId,
                    ModuleCode = moduleCode
                };
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ ApiRoute }/statistics", SerializeRequestPayload(criteria));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ApiRoute}/statistics"));

                return await MapApiEntityResponseAsync<ApprovalHistoryStatisticsDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalHistoryStatisticsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ApprovalHistoryDto>> SearchLatestApprovalHistoriesAsync(
            IEnumerable<Guid> entityIds)
        {
            try
            {
                var criteria = new ApprovalHistoriesCriteria()
                {
                    EntityIds = entityIds,
                    LatestBatchOnly = true
                };
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ ApiRoute }/latest", SerializeRequestPayload(criteria));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ApiRoute}/latest"));

                return await MapApiCollectionResponseAsync<ApprovalHistoryDto>(response.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApprovalHistoryDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<EntityStatusDto>> SearchEntityApprovalInformation(
            EntityStatusCriteria criteria)
        {
            try
            {
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/entities/status", SerializeRequestPayload(criteria));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ApiRoute}/entities/status"));

                return await MapApiCollectionResponseAsync<EntityStatusDto>(response.Content);
            }
            catch(Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<EntityStatusDto>(exception.Message);
            }
        }
    }
}
