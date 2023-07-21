using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class ReportsService
        : EntityServiceBase<AdministrationDbContext>, IReportsService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IReportGenerateDirector _reportGenerateDirector;
        private readonly IBackgroundJobEventBus _backgroundJobService;

        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ReportsService> logger,

            IServiceProvider serviceProvider,
            IReportGenerateDirector reportGenerateDirector,
            IBackgroundJobEventBus backgroundJobService)
            : base(context, context.UserContext, mapper, logger)
        {
            _serviceProvider = serviceProvider;
            _reportGenerateDirector = reportGenerateDirector;
            _backgroundJobService = backgroundJobService;
        }

        public async Task<Response<List<ReportDto>>> GetReportsAsync(
            Request<ReportsCriteria> request)
        {
            var queryRequest = new GetReportsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<ReportDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            return Response<List<ReportDto>>.Success(
                Mapper.Map<List<ReportDto>>(queryResult.Data), queryResult.TotalCount);
        }

        public async Task<Response<ReportDetailsDto>> GetReportAsync(Guid id)
        {
            var criteria = new ReportsCriteria() { Id = id };
            var request = new Request<ReportsCriteria>(criteria);
            var queryRequest = new GetReportsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                return Response<ReportDetailsDto>.NotFoundError(queryResult.ErrorMessage);
            }
            var report = queryResult.Data.FirstOrDefault();
            var reportDetails = Mapper.Map<ReportDetailsDto>(report);

            // Execute the population of filter options
            var optionFactory = ReportOptionFactory
                .InitializeFactories(_serviceProvider)
                .GetReportOptionFactory(reportDetails?.EntityType ?? EntityType.None);
            if (optionFactory != null)
            {
                await optionFactory.ExecuteFilterGroupOptionUpdateAsync(reportDetails?.ReportFilters);
            }

            return Response<ReportDetailsDto>.Success(reportDetails);
        }

        public async Task<Response<ReportDetailsDto>> CreateReportAsync(ReportCreateDto payload)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ReportDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            // Assign and create the report based on the payload provided
            var reportCreate = Mapper.Map<Report>(payload);
            var createRequest = new CreateEntitiesCommand<Report>(
                DbContext, reportCreate);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                return Response<ReportDetailsDto>.DatabaseRequestError(createResult.ErrorMessage);
            }
            var createdReport = createResult.Data?.FirstOrDefault();

            // Create the associated report row groups
            var createdRowGroups = await CreateRowGroupsAsync(createdReport.Id,
                Mapper.Map<ICollection<ReportColumnDto>>(createdReport.ReportColumns), 
                payload.ReportRowGroups);

            // Assign entity mapping
            var mappedEntity = Mapper.Map<ReportDetailsDto>(createdReport);
            mappedEntity.ReportRowGroups = Mapper.Map<ICollection<ReportRowGroupDto>>(createdRowGroups);
            return Response<ReportDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ReportDetailsDto>> UpdateReportAsync(Guid id, ReportUpdateDto payload)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ReportDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            // Validate duplicate records on payload
            if (payload.ReportFilters.HasDuplicate(item => item.FieldName) ||
                payload.ReportColumns.HasDuplicate(item => item.FieldName) ||
                payload.ReportRowGroups.HasDuplicate(item => item.ReportColumnFieldName))
            {
                return Response<ReportDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DuplicateError));
            }

            // Delete the associated ReportFilter
            var filtersQuery = new GetReportFiltersQuery(DbContext, id);
            var filtersResult = await filtersQuery.ExecuteQueryAsync();
            if (filtersResult.Failed)
            {
                return Response<ReportDetailsDto>.DatabaseRequestError(
                    filtersResult.ErrorMessage);
            }
            if (!filtersResult.Data.IsNullOrEmpty())
            {
                var filterGroupDeleteQuery = new DeleteEntitiesCommand<ReportFilter>(
                    DbContext, filtersResult.Data.ToArray());
                await filterGroupDeleteQuery.ExecuteAsync();
            }

            // Delete the associated ReportRowGroups
            var rowGroupQuery = new GetReportRowGroupsQuery(DbContext, id);
            var rowGroupResult = await rowGroupQuery.ExecuteQueryAsync();
            if (rowGroupResult.Failed)
            {
                return Response<ReportDetailsDto>.DatabaseRequestError(
                    rowGroupResult.ErrorMessage);
            }
            if (!rowGroupResult.Data.IsNullOrEmpty())
            {
                var rowGroupDeleteQuery = new DeleteEntitiesCommand<ReportRowGroup>(
                    DbContext, rowGroupResult.Data.ToArray());
                await rowGroupDeleteQuery.ExecuteAsync();
            }

            // Delete the associated ReportColumns
            var columnQuery = new GetReportColumnsQuery(DbContext, id);
            var columnResult = await columnQuery.ExecuteQueryAsync();
            if (columnResult.Failed)
            {
                return Response<ReportDetailsDto>.DatabaseRequestError(
                    columnResult.ErrorMessage);
            }
            if (!columnResult.Data.IsNullOrEmpty())
            {
                var rowColumnDeleteQuery = new DeleteEntitiesCommand<ReportColumn>(
                    DbContext, columnResult.Data.ToArray());
                await rowColumnDeleteQuery.ExecuteAsync();
            }

            var updatedReportResponse = await UpdateEntityAsync<Report, ReportUpdateDto, 
                ReportsCriteria, ReportDetailsDto>(id, payload);
            if (updatedReportResponse.Failed)
            {
                return Response<ReportDetailsDto>.DatabaseRequestError(
                    columnResult.ErrorMessage);
            }
            var updatedReport = updatedReportResponse.Data;

            // Create the associated report row groups
            var createdRowGroups = await CreateRowGroupsAsync(updatedReport.Id, 
                updatedReport.ReportColumns, payload.ReportRowGroups);

            updatedReportResponse.Data.ReportRowGroups = Mapper.Map<ICollection<ReportRowGroupDto>>(createdRowGroups);
            return updatedReportResponse;
        }

        public async Task<Response<ReportDetailsDto>> DeleteReportAsync(Guid id)
        {
            return await DeleteEntityAsync<
                Report,
                ReportDetailsDto>(id);
        }

        public async Task<Response<List<ReportTemplateDto>>> GetReportTemplatesAsync()
        {
            try
            {
                var reportTemplates = new List<ReportTemplateDto>();
                var reportTemplateInstances = ReportTemplateFactory.GetReportTemplateInstances();

                reportTemplateInstances?.ForEach(reportTemplateInstance =>
                {
                    var reportTemplateDirector = new ReportTemplateDirector(reportTemplateInstance);
                    var reportTemplate = reportTemplateDirector.GenerateTemplate();
                    reportTemplates.Add(reportTemplate.GetReportTemplate());
                });

                var response = Response<List<ReportTemplateDto>>.Success(reportTemplates);
                return await Task.Run(() => response);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ReportTemplateDto>>.BadRequestError(
                    $"Error while retrieving report templates.");
            }
        }

        public async Task<Response<ReportGenerateResponseDto>> GenerateAsync(
            Guid id,
            ReportGenerateRequestDto payload)
        {
            try
            {
                // Get report details
                var reportResponse = await GetReportAsync(id);
                if (!reportResponse.Succeeded)
                    Response<List<ReportTemplateDto>>.BadRequestError(reportResponse.Errors.ToArray());

                // Get the associated factory to be converted based on provided report details
                var reportDetails = reportResponse.Data;
                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(_serviceProvider, reportDetails, payload)
                    .GetReportGenerateFactory();

                // Execute the generate on director
                _reportGenerateDirector.SetReportGenerate(reportGenerate);
                var generatedReportViewTable = await _reportGenerateDirector.GenerateViewTableAsync();

                var generatedReportResponse = new ReportGenerateResponseDto() { Entities = generatedReportViewTable.DataRecords };
                return Response<ReportGenerateResponseDto>.Success(generatedReportResponse, generatedReportViewTable.TotalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ReportGenerateResponseDto>.BadRequestError(
                    $"Error while generating report.");
            }
        }

        public async Task<Response<JobSummaryDto>> ExportAsync(Guid id, ReportExportRequestDto payload)
        {
            try
            {
                // Validate File Type to be outputted
                if (payload.FileType == FileType.None)
                {
                    return Response<JobSummaryDto>.Success(new JobSummaryDto());
                }

                // Get report details
                var reportResponse = await GetReportAsync(id);
                if (!reportResponse.Succeeded)
                    Response<List<ReportTemplateDto>>.BadRequestError(reportResponse.Errors.ToArray());

                // Get the associated factory to be converted based on provided report details
                var reportGenerateRequest = new ReportGenerateRequestDto()
                {
                    FilterRequest = payload.FilterRequest
                };
                var reportDetails = reportResponse.Data;
                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(_serviceProvider, reportDetails, reportGenerateRequest)
                    .GetReportGenerateFactory();

                // Execute export generate on director
                var jobSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.ReportAttachment,
                    ReferenceObject = payload.ReferenceObject
                };

                _reportGenerateDirector.SetReportGenerate(reportGenerate);

                var backgroundJobRequest = new ExportReportBackgroundJob()
                {
                    ReportId = reportDetails.Id,
                    FileType = payload.FileType,
                    JobSummary = jobSummary
                };
                _backgroundJobService.Publish(backgroundJobRequest);

                return Response<JobSummaryDto>.Success(jobSummary);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<JobSummaryDto>.BadRequestError(
                    $"Error while exporting report.");
            }
        }

        #region Private Methods
        private async Task<ICollection<ReportRowGroupDto>> CreateRowGroupsAsync(
            Guid reportId,
            ICollection<ReportColumnDto> sourceColumns,
            ICollection<ReportRowGroupSaveDto> requestPayload)
        {
            var reportRowGroups = requestPayload?.ToList().Select(rowGroup =>
            {
                return new ReportRowGroup()
                {
                    ReportId = reportId,
                    DisplayOrder = rowGroup.DisplayOrder,
                    ReportColumnId = sourceColumns
                        .FirstOrDefault(column => column.FieldName == rowGroup.ReportColumnFieldName).Id
                };
            })?.ToArray();
            var createRowRequest = new CreateEntitiesCommand<ReportRowGroup>(
                DbContext, reportRowGroups);
            var createRowResult = await createRowRequest.ExecuteAsync();
            if (createRowResult.Failed)
            {
                return null;
            }
            return Mapper.Map<ICollection<ReportRowGroupDto>>(createRowResult.Data);
        }
        #endregion
    }
}
