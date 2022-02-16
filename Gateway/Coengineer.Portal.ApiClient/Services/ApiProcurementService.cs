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
        private readonly IApiApprovalService _apiApprovalService;
        private readonly IApiCompanyService _apiCompanyService;
        private readonly IApiUserService _apiUserService;
        private readonly IApiAttachmentService _apiAttachmentService;

        public ApiProcurementService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,
            IApiProjectService apiProjectService,
            IApiProjectBudgetService apiProjectBudgetService,
            IApiUserService apiUserService,
            IApiCompanyService apiCompanyService,
            IApiApprovalService apiApprovalService,
            IApiAttachmentService apiAttachmentService) :
          base(apiConfig.AccountingUrl, 
              ApiConstants.ApiRouteProcurements, 
              httpClient,
              serviceProvider)
        {
            _apiProjectService = apiProjectService;
            _apiProjectBudgetService = apiProjectBudgetService;
            _apiApprovalService = apiApprovalService;
            _apiCompanyService = apiCompanyService;
            _apiUserService = apiUserService;
            _apiAttachmentService = apiAttachmentService;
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

                if (!procurementResponse.Data.IsNullOrEmpty())
                {
                    // Obtain and assign the associated approval status
                    foreach (var record in procurementResponse.Data)
                    {
                        var approvalRequest = new ApprovalStatusRequestDto()
                        {
                            EntityId = record.Id,
                            EntityType = EntityType.Procurement,
                            EntityParentId = record.EntityId
                        };
                        var approvalStatus = await _apiApprovalService.GetAllApprovalStatusAsync(approvalRequest);
                        record.Status = approvalStatus.Data?.Status ?? ApprovalStatus.None;
                        record.ApprovalProcessor = approvalStatus.Data?.ApprovalProcessor;
                    }

                    if (!criteria.Statuses.IsNullOrEmpty())
                    {
                        procurementResponse.Data = procurementResponse.Data
                            .Where(data => criteria.Statuses.Contains(data.Status))
                            .ToList();
                        procurementResponse.TotalCount = procurementResponse.Data.Count;
                    }
                }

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

                if (procurementResponse.Data != null)
                {
                    // Get Global Tax Percentage
                    var companySettings = await _apiCompanyService.GetSettingsAsync();
                    if (companySettings.Succeeded)
                    {
                        var taxSetting = companySettings.Data
                            .SelectMany(category => category.Settings)
                            .FirstOrDefault(setting =>
                                setting.Code == SettingConstants.CompanyProcurementDefaultTaxPercentage)
                            ?.Value;
                        if (taxSetting != null && int.TryParse(taxSetting, out var taxPercentage))
                            procurementResponse.Data.TaxPercent = taxPercentage;
                    }

                    // Obtain and assign the associated approval status
                    var approvalRequest = new ApprovalStatusRequestDto()
                    {
                        EntityId = procurementResponse.Data.Id,
                        EntityType = EntityType.Procurement,
                        EntityParentId = procurementResponse.Data.EntityId
                    };
                    var approvalStatus = await _apiApprovalService.GetAllApprovalStatusAsync(approvalRequest);
                    procurementResponse.Data.Status = approvalStatus.Data?.Status ?? ApprovalStatus.None;
                    procurementResponse.Data.ApprovalProcessor = approvalStatus.Data?.ApprovalProcessor;

                    // Get Related Attachments
                    if (procurementResponse.Data.Vendor != null)
                    {
                        var criteria = new AttachmentsCriteriaDto()
                        {
                            EntityId = procurementResponse.Data.Vendor.Id,
                            EntityType = EntityType.Procurement
                        };
                        var attachmentsResponse = await _apiAttachmentService.GetAttachmentsAsync(criteria);
                        procurementResponse.Data.Vendor.Attachments = attachmentsResponse.Data;
                    }
                }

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

                if (procurementResponse.Data != null)
                {
                    // Upload the Attachments
                    await _apiAttachmentService.CreateAttachmentRequestAsync(
                        procurementResponse.Data.Vendor.Id,
                        EntityType.Procurement,
                        createPayload.Vendor?.Attachments);

                    // Obtain and assign the associated approval status
                    var approvalRequest = new ApprovalStatusRequestDto()
                    {
                        EntityId = procurementResponse.Data.Id,
                        EntityType = EntityType.Procurement,
                        EntityParentId = procurementResponse.Data.EntityId
                    };
                    var approvalStatus = await _apiApprovalService.GetAllApprovalStatusAsync(approvalRequest);
                    procurementResponse.Data.Status = ApprovalStatus.Drafted;
                }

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

                if (procurementResponse.Data != null)
                {
                    // Upload the Attachments
                    await _apiAttachmentService.SaveAttachmentRequestAsync(
                        procurementResponse.Data.Vendor.Id,
                        EntityType.Procurement,
                        payload.Vendor?.Attachments);

                    // Obtain and assign the associated approval status
                    var approvalRequest = new ApprovalStatusRequestDto()
                    {
                        EntityId = procurementResponse.Data.Id,
                        EntityType = EntityType.Procurement,
                        EntityParentId = procurementResponse.Data.EntityId
                    };
                    var approvalStatus = await _apiApprovalService.GetAllApprovalStatusAsync(approvalRequest);
                    procurementResponse.Data.Status = ApprovalStatus.Drafted;
                }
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
