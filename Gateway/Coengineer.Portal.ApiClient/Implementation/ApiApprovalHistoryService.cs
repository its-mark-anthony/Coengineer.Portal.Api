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

        public async Task<ServiceEntityResponse<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId,
            ModuleCode moduleCode)
        {
            try
            {
                var request = new DbRequest<ApprovalHistoriesCriteria>(new ApprovalHistoriesCriteria()
                {
                    ApproverId = approverId,
                    ModuleCode = moduleCode
                });
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync(request.ToParameterQueryString($"/{ ApiRoute }/statistics"));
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

        public async Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetLatestApprovalHistoriesAsync(
            IEnumerable<Guid> entityIds)
        {
            try
            {
                var request = new DbRequest<ApprovalHistoriesCriteria>(new ApprovalHistoriesCriteria()
                {
                    EntityIds = entityIds,
                });
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync(request.ToParameterQueryString($"/{ ApiRoute }/latest"));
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
    }
}
