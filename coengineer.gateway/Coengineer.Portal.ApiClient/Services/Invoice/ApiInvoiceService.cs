using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ApiInvoiceService : ApiClientBase, IApiInvoiceService
    {
        private readonly IBackgroundJobEventBus _backgroundJobService;
        private readonly IReportGenerateDirector _reportGenerateDirector;

        public ApiInvoiceService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IBackgroundJobEventBus backgroundJobService,
            IReportGenerateDirector reportGenerateDirector)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteInvoices,
                httpClient,
                serviceProvider)
        {
            _backgroundJobService = backgroundJobService;
            _reportGenerateDirector = reportGenerateDirector;
        }

        public async Task<Response<List<InvoiceDto>>> GetInvoicesAsync(
            InvoicesCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ ApiRoute }{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<InvoiceDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<InvoiceDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<InvoiceDto>(exception.Message);
            }
        }

        public async Task<Response<InvoiceDto>> GetInvoiceAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<InvoiceDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<InvoiceDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateInvoiceAsync(InvoiceCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, InvoiceCreateDto>(
                    payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        
        public async Task<Response<IdResponseDto>> UpdateInvoiceAsync(
            Guid id,
            InvoiceUpdateDto payload)
        {
            try
            {
                return await UpdateEntityAsync<IdResponseDto, InvoiceUpdateDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchInvoiceAsync(
             Guid id,
             InvoicePatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, InvoicePatchDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> RaiseInvoiceAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/raise";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync(apiEndPoint, null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> DeleteInvoiceAsync(Guid id)
        {
            try
            {
                return await DeleteEntityAsync<IdResponseDto>(id, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<List<InvoiceLineItemDto>>> GetInvoiceLineItemsAsync(Guid invoiceId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{invoiceId}/lineItems";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<InvoiceLineItemDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<InvoiceLineItemDto>>(exception.Message);
            }
        }

        public async Task<Response<InvoiceLineItemDto>> GetInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{invoiceId}/lineItems/{lineItemId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<InvoiceLineItemDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<InvoiceLineItemDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateInvoiceLineItemAsync(
            Guid invoiceId,
            InvoiceLineItemSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{invoiceId}/lineItems";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId,
            InvoiceLineItemSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{invoiceId}/lineItems/{lineItemId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId,
            InvoiceLineItemPatchDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{invoiceId}/lineItems/{lineItemId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PatchAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.PatchEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> DeleteInvoiceLineItemAsync(
            Guid invoiceId,
            Guid lineItemId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{invoiceId}/lineItems/{lineItemId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).DeleteAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<bool>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }

        public async Task<Response<JobSummaryDto>> ExportAsync(ReportExportRequestDto payload)
        {
            try
            {
                var reportDetails = new ReportDetailsDto()
                {
                    EntityType = EntityType.Invoice,
                };
                var reportGenerateRequest = new ReportGenerateRequestDto()
                {
                    FilterRequest = payload.FilterRequest
                };
                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(ServiceProvider, reportDetails, reportGenerateRequest)
                    .GetReportGenerateFactory();

                var jobSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.ReportAttachment,
                    ReferenceObject = payload.ReferenceObject
                };

                _reportGenerateDirector.SetReportGenerate(reportGenerate);

                var backgroundJobRequest = new ExportReportBackgroundJob()
                {
                    ReportId = Guid.NewGuid(),
                    FileType = payload.FileType,
                    JobSummary = jobSummary
                };
                _backgroundJobService.Publish(backgroundJobRequest);

                return Response<JobSummaryDto>.Success(jobSummary);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<JobSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> GetInvoicePreviewAsync(Guid id)
        {
            try
            {
                var reportDetails = new ReportDetailsDto()
                {
                    EntityType = EntityType.Invoice,
                };
                var reportGenerateRequest = new ReportGenerateRequestDto()
                {
                    FilterRequest = new ReportProjectInvoiceRequestDto { InvoiceId = id }
                };

                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(ServiceProvider, reportDetails, reportGenerateRequest)
                    .GetReportGenerateFactory();

                _reportGenerateDirector.SetReportGenerate(reportGenerate);
                var procurementPdf = await _reportGenerateDirector.GeneratePdfDocumentAsync();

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

        public async Task<Response<AttachmentDto>> GetInvoiceAttachmentsByZipAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/attachments";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<AttachmentDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }

        public async Task<Response<InvoiceDetailSummaryDto>> GetInvoiceDetailSummaryAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/summary";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, apiEndPoint));

                return await MapApiEntityResponseAsync<InvoiceDetailSummaryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<InvoiceDetailSummaryDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> SplitInvoiceAsync(Guid id, InvoiceSplitSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/split";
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
    }
}
