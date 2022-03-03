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
    public class ApiProcurementService : ApiClientBase, IApiProcurementService
    {
        private readonly IApiProjectService _apiProjectService;
        private readonly IApiProjectBudgetService _apiProjectBudgetService;
        private readonly IApiUserService _apiUserService;

        public ApiProcurementService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,
            IApiProjectService apiProjectService,
            IApiProjectBudgetService apiProjectBudgetService,
            IApiUserService apiUserService) :
          base(apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteProcurements, 
              httpClient,
              serviceProvider)
        {
            _apiProjectService = apiProjectService;
            _apiProjectBudgetService = apiProjectBudgetService;
            _apiUserService = apiUserService;
        }

        public async Task<Response<List<ProcurementSummaryDto>>> GetProcurementsAsync(
            ProcurementsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ProcurementsCriteria>(criteria);
                var apiEndPoint = $"/{ApiRoute}{ apiCriteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var procurementResponse = await MapApiEntityResponseAsync<List<ProcurementSummaryDto>>(
                    apiResponse.Content);
                return procurementResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProcurementSummaryDto>>(exception.Message);
            }
        }

        public async Task<Response<ProcurementDto>> GetProcurementAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var procurementResponse = await MapApiEntityResponseAsync<ProcurementDto>(apiResponse.Content);
                return procurementResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementDto>(exception.Message);
            }
        }


        public async Task<Response<ProcurementDto>> CreateProcurementAsync(ProcurementCreateDto payload)
        {
            try
            {
                var createPayload = Mapper.Map<ProcurementCreate>(payload);

                //Get User Information if provided User Id.
                if (createPayload.Delivery != null && createPayload.Delivery.ContactUserId != null)
                {
                    var userQuery = await _apiUserService.GetUserAsync(createPayload.Delivery.ContactUserId.Value);
                    createPayload.Delivery.ContactUserName = userQuery.Data?.FullName ?? string.Empty;
                }
                createPayload.OrderNo = await DetermineNextOrderNo(createPayload.EntityId);

                var procurementResponse = await CreateEntityAsync<ProcurementDto,
                    ProcurementCreate>(createPayload, ApiRequester.Admin);

                return procurementResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementDto>(exception.Message);
            }
        }

        public async Task<Response<ProcurementDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto payload)
        {
            try
            {
                //Get User Information if provided User Id.
                if (payload.Delivery != null && payload.Delivery.ContactUserId != null)
                {
                    var userQuery = await _apiUserService.GetUserAsync(payload.Delivery.ContactUserId.Value);
                    payload.Delivery.ContactUserName = userQuery.Data?.FullName ?? string.Empty;
                }

                var procurementResponse = await UpdateEntityAsync<ProcurementDto,
                    ProcurementUpdateDto>(id, payload, ApiRequester.Admin);
                return procurementResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementDto>(exception.Message);
            }
        }

        public async Task<Response<ProcurementDto>> CloneProcurementAsync(Guid id)
        {
            try
            {
                var procurementResponse = await GetProcurementAsync(id);
                var payload = new ProcurementCloneDto()
                {
                    OrderNo = await DetermineNextOrderNo(procurementResponse.Data.EntityId)
                };

                var apiEndPoint = $"/{ApiRoute}/{id}/clone";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<ProcurementDto>(apiResponse.Content);

            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProcurementItemDto>>> GetProcurementItemsAsync(Guid procurementId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/items";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var lineItems = await MapApiEntityResponseAsync<List<ProcurementItemDto>>(apiResponse.Content);

                if (!lineItems.Data.IsNullOrEmpty())
                {
                    var procurementResponse = await GetProcurementAsync(procurementId);

                    // Get Budget Code
                    foreach(var item in lineItems.Data)
                    {
                        var criteria = new ProjectBudgetCriteria()
                        {
                            Id = item.BudgetId
                        };
                        var budgetResponse = await _apiProjectBudgetService.GetProjectBudgetsAsync(
                            procurementResponse.Data.EntityId,
                            criteria);

                        if (!budgetResponse.Data.IsNullOrEmpty())
                            item.Code = budgetResponse.Data.FirstOrDefault().Code;
                    }
                }

                return lineItems;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProcurementItemDto>>(exception.Message);
            }
        }

        public async Task<Response<ProcurementItemDto>> GetProcurementItemAsync(
            Guid procurementId,
            Guid itemId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/items/{itemId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var lineItem = await MapApiEntityResponseAsync<ProcurementItemDto>(apiResponse.Content);

                if (lineItem.Data != null)
                {
                    // Get Budget Code
                    var procurementResponse = await GetProcurementAsync(procurementId);
                    var criteria = new ProjectBudgetCriteria()
                    {
                        Id = lineItem.Data.BudgetId
                    };
                    var budgetResponse = await _apiProjectBudgetService.GetProjectBudgetsAsync(
                        procurementResponse.Data.EntityId,
                        criteria);

                    if (!budgetResponse.Data.IsNullOrEmpty())
                        lineItem.Data.Code = budgetResponse.Data.FirstOrDefault().Code;
                }

                return lineItem;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementItemDto>(exception.Message);
            }
        }

        public async Task<Response<ProcurementItemDto>> CreateProcurementItemAsync(
            Guid procurementId,
            ProcurementItemCreateDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/items";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));
                
                return await MapApiEntityResponseAsync<ProcurementItemDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementItemDto>(exception.Message);
            }
        }

        public async Task<Response<ProcurementItemDto>> UpdateProcurementItemAsync(
            Guid procurementId,
            Guid itemId,
            ProcurementItemUpdateDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/items/{itemId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<ProcurementItemDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementItemDto>(exception.Message);
            }
        }

        public async Task<Response<ProcurementItemDto>> DeleteProcurementItemAsync(
            Guid procurementId,
            Guid itemId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/items/{itemId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).DeleteAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<ProcurementItemDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementItemDto>(exception.Message);
            }
        }

        private async Task<string> DetermineNextOrderNo(Guid entityId)
        {
            var procurementsSummary = await GetProcurementsAsync(
                new ProcurementsCriteriaDto()
                {
                    EntityId = entityId
                });

            var projectResponse = await _apiProjectService.SearchProjectsAsync(
                new ProjectsCriteria()
                {
                    Id = entityId
                });
            if (projectResponse.Failed || projectResponse.Data.IsNullOrEmpty())
                throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, projectResponse));

            var projectCode = projectResponse.Data.FirstOrDefault().Code;
            if (string.IsNullOrEmpty(projectCode))
                projectCode = GlobalConstants.DefaultProjectCode;

            return await Task.Run(
                () => $"{projectCode}-PO-{++procurementsSummary.TotalCount:000}");
        }
    }
}
