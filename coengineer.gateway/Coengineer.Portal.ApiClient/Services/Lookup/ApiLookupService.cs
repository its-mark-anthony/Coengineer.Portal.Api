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
    public class ApiLookupService : ApiClientBase, IApiLookupService
    {
        public ApiLookupService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteAdministrationLookup,
              httpClient,
              serviceProvider)
        { }

        public async Task<Response<List<ApprovalPathDto>>> GetApprovalPathsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/approval-paths";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ApprovalPathDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ApprovalPathDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ClientDto>>> GetClientsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/clients";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ClientDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ClientDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectClientContractDto>>> GetContractsAsync(Guid projectId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/client-contracts/{projectId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ProjectClientContractDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectClientContractDto>>(exception.Message);
            }
        }

        public async Task<Response<List<DepartmentDto>>> GetDepartmentAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/departments";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<DepartmentDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<DepartmentDto>>(exception.Message);
            }
        }

        public async Task<Response<List<PositionDto>>> GetPositionsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/positions";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<PositionDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<PositionDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetsAsync(Guid projectId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/project-budgets/{projectId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ProjectBudgetDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectBudgetDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/projects";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ProjectDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectClientPurchaseOrderDto>>> GetPurchaseOrdersAsync(Guid projectId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/projects/{projectId}/client-purchase-orders";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ProjectClientPurchaseOrderDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectClientPurchaseOrderDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectTaskDto>>> GetProjectTasksAsync(Guid projectId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/projects/{projectId}/project-tasks";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ProjectTaskDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectTaskDto>>(exception.Message);
            }
        }

        public async Task<Response<List<UserDto>>> GetUsersAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/users";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<UserDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<UserDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ContactDto>>> GetContactsAsync(ContactCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/contacts{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ContactDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ContactDto>>(exception.Message);
            }
        }

        public async Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/vendors{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiCollectionResponseAsync<VendorDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<VendorDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectDto>>> GetCompanyProjectsAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/companies/{id}/projects";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ProjectDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<Response<List<CurrencyDto>>> GetCurrenciesAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/currencies";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiCollectionResponseAsync<CurrencyDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<CurrencyDto>(exception.Message);
            }
        }

        public async Task<Response<List<DeliveryDto>>> GetDeliveriesAsync(DeliveryCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/deliveries{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiCollectionResponseAsync<DeliveryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<DeliveryDto>(exception.Message);
            }
        }
    }
}
