using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiProcurementService : ApiClientBase, IApiProcurementService
    {
        private readonly IBackgroundJobEventBus _backgroundJobService;
        private readonly IReportGenerateDirector _reportGenerateDirector;

        public ApiProcurementService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IBackgroundJobEventBus backgroundJobService,
            IReportGenerateDirector reportGenerateDirector)
            : base(apiConfig.AdministrationUrl,
              ApiConstants.ApiRouteProcurements,
              httpClient,
              serviceProvider)
        {
            _backgroundJobService = backgroundJobService;
            _reportGenerateDirector = reportGenerateDirector;
        }

        public async Task<Response<List<ProcurementDto>>> GetProcurementsAsync(ProcurementsCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var procurementResponse = await MapApiEntityResponseAsync<List<ProcurementDto>>(
                    apiResponse.Content);
                return procurementResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProcurementDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ProcurementDetailSummaryDto>>> GetProcurementSummariesAsync(ProcurementsCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/summaries/{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var procurementResponse = await MapApiEntityResponseAsync<List<ProcurementDetailSummaryDto>>(
                    apiResponse.Content);
                return procurementResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProcurementDetailSummaryDto>>(exception.Message);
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

        public async Task<Response<IdResponseDto>> CreateProcurementAsync(ProcurementCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, ProcurementCreateDto>(
                    payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto payload)
        {
            try
            {
                return await UpdateEntityAsync<IdResponseDto, ProcurementUpdateDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchProcurementAsync(
            Guid id,
            ProcurementPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, ProcurementPatchDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CloneProcurementAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/clone";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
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

        public async Task<Response<List<ProcurementLineItemDto>>> GetProcurementLineItemsAsync(Guid procurementId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/lineItems";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<List<ProcurementLineItemDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProcurementLineItemDto>>(exception.Message);
            }
        }

        public async Task<Response<ProcurementLineItemDto>> GetProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/lineItems/{lineItemId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<ProcurementLineItemDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementLineItemDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateProcurementLineItemAsync(
            Guid procurementId,
            ProcurementLineItemSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/lineItems";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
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

        public async Task<Response<IdResponseDto>> UpdateProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId,
            ProcurementLineItemSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/lineItems/{lineItemId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(apiEndPoint, SerializeRequestPayload(payload));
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

        public async Task<Response<IdResponseDto>> PatchProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId,
            ProcurementLineItemPatchDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/lineItems/{lineItemId}";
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

        public async Task<Response<bool>> DeleteProcurementLineItemAsync(
            Guid procurementId,
            Guid lineItemId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{procurementId}/lineItems/{lineItemId}";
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
                    EntityType = EntityType.Procurement,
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

        public async Task<Response<AttachmentDto>> ExportPreviewAsync(ReportExportRequestDto payload)
        {
            try
            {
                var reportDetails = new ReportDetailsDto()
                {
                    EntityType = EntityType.Procurement,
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

                var reportManagerMap = new Dictionary<FileType, Func<Task<FileData>>>()
                {
                    { FileType.Xlsx, _reportGenerateDirector.GenerateExcelDocumentAsync },
                    { FileType.Csv, _reportGenerateDirector.GenerateCsvDocumentAsync },
                    { FileType.Pdf, _reportGenerateDirector.GeneratePdfDocumentAsync }
                };
                var result = reportManagerMap.TryGetValue(payload.FileType, out var generateOutput);
                if (!result)
                {
                    return Response<AttachmentDto>
                        .Error(System.Net.HttpStatusCode.BadRequest, new Error(ErrorCode.InvalidRequest, "Invalid file type."));
                }

                var output = await generateOutput();
                return Response<AttachmentDto>.Success(new AttachmentDto()
                {
                    EntityType = AttachmentEntityType.Procurement,
                    Content = (output.Content != null && output.Content.Length > 0) ?
                        Convert.ToBase64String(output.Content) : null,
                    SavedFileName = output.FileName,
                    FileName = output.FileName,
                });
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> GetProcurementPreviewAsync(Guid id)
        {
            try
            {
                var reportDetails = new ReportDetailsDto()
                {
                    EntityType = EntityType.Procurement,
                };
                var reportGenerateRequest = new ReportGenerateRequestDto()
                {
                    FilterRequest = new ReportProjectProcurementRequestDto { ProcurementId = id }
                };

                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(ServiceProvider, reportDetails, reportGenerateRequest)
                    .GetReportGenerateFactory();

                _reportGenerateDirector.SetReportGenerate(reportGenerate);
                var procurementPdf = await _reportGenerateDirector.GeneratePdfDocumentAsync();

                return Response<AttachmentDto>.Success(new AttachmentDto()
                {
                    EntityId = id,
                    EntityType = AttachmentEntityType.Procurement,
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

        public async Task<Response<AttachmentDto>> GetProcurementAttachmentsByZipAsync(Guid id)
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

        public async Task<Response<ProcurementDetailSummaryDto>> GetProcurementDetailSummaryAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/summary";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, apiEndPoint));

                return await MapApiEntityResponseAsync<ProcurementDetailSummaryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProcurementDetailSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProcurementVendorInvoiceDto>>> GetProcurementInvoiceVendorsAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/vendor-invoices";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ProcurementVendorInvoiceDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProcurementVendorInvoiceDto>(exception.Message);
            }
        }

        public async Task<Response<IdsResponseDto>> UploadProcurementInvoiceVendorAsync(
            Guid id,
            AttachmentRequestsDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/vendor-invoices";
                var apiResponse = await ApiHttpClient()
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdsResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdsResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> RemoveProcurementInvoiceVendorAsync(
            Guid id,
            Guid invoiceId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/vendor-invoices/{invoiceId}";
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

        public async Task<Response<AttachmentDto>> GetProcurementVendorInvoiceFileAsync(Guid id, Guid invoiceId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/vendor-invoices/{invoiceId}/download";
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

        public async Task<Response<AttachmentDto>> GetProcurementVendorInvoicesByZipAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/vendor-invoices/download";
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

        #region Docket
        public async Task<Response<List<ProcurementDocketDto>>> GetProcurementDocketsAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/dockets";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ProcurementDocketDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProcurementDocketDto>(exception.Message);
            }
        }

        public async Task<Response<IdsResponseDto>> UploadProcurementDocketAsync(
            Guid id,
            AttachmentRequestsDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/dockets";
                var apiResponse = await ApiHttpClient()
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdsResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdsResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> RemoveProcurementDocketAsync(
            Guid id,
            Guid docketId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/dockets/{docketId}";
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

        public async Task<Response<AttachmentDto>> GetProcurementDocketFileAsync(Guid id, Guid docketId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/dockets/{docketId}/download";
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

        public async Task<Response<AttachmentDto>> GetProcurementDocketsByZipAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/dockets/download";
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
        #endregion

        #region Invoice
        public async Task<Response<List<ProcurementInvoiceDto>>> GetProcurementInvoicesAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/invoices";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ProcurementInvoiceDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProcurementInvoiceDto>(exception.Message);
            }
        }

        public async Task<Response<IdsResponseDto>> UploadProcurementInvoiceAsync(
            Guid id,
            AttachmentRequestsDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/invoices";
                var apiResponse = await ApiHttpClient()
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdsResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdsResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> RemoveProcurementInvoiceAsync(
            Guid id,
            Guid invoiceId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/invoices/{invoiceId}";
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

        public async Task<Response<AttachmentDto>> GetProcurementInvoiceFileAsync(Guid id, Guid invoiceId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/invoices/{invoiceId}/download";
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

        public async Task<Response<AttachmentDto>> GetProcurementInvoicesByZipAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/invoices/download";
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
        #endregion
    }
}
