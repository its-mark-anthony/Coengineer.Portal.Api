using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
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

        private readonly IReportQuery _reportQuery;
        private readonly IReportCreateCommand _reportCreateCommand;
        private readonly IReportUpdateCommand _reportUpdateCommand;
        private readonly IReportDeleteCommand _reportDeleteCommand;
        private readonly IReportRowGroupCreateCommand _reportRowGroupCreateCommand;

        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ReportsService> logger,

            IServiceProvider serviceProvider,
            IReportGenerateDirector reportGenerateDirector,
            IBackgroundJobEventBus backgroundJobService,

            IReportQuery reportQuery,
            IReportCreateCommand reportCreateCommand,
            IReportUpdateCommand reportUpdateCommand,
            IReportDeleteCommand reportDeleteCommand,
            IReportRowGroupCreateCommand reportRowGroupCreateCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _serviceProvider = serviceProvider;
            _reportGenerateDirector = reportGenerateDirector;
            _backgroundJobService = backgroundJobService;

            _reportQuery = reportQuery;
            _reportCreateCommand = reportCreateCommand;
            _reportUpdateCommand = reportUpdateCommand;
            _reportDeleteCommand = reportDeleteCommand;
            _reportRowGroupCreateCommand = reportRowGroupCreateCommand;
        }

        public async Task<Response<List<ReportDto>>> GetReportsAsync(ReportsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ReportCriteria>(criteria);
                var reports = await _reportQuery
                    .GetQuery(listCriteria)
                    .Cast<ReportDto>()
                    .ToListAsync();

                return Response<List<ReportDto>>.Success(reports, _reportQuery.GetTotalCount());

            }
            catch(Exception ex)
            {
                Logger.LogError(ex, $"Error while getting reports.");
                return Response<List<ReportDto>>.BadRequestError(
                    $"Error while getting reports..");
            }
        }

        public async Task<Response<ReportDetailsDto>> GetReportAsync(Guid id)
        {
            try
            {
                var report = await _reportQuery
                    .GetQuery(new ReportCriteria { Id = id})
                    .FirstOrDefaultAsync();
                if (report == null)
                {
                    return Response<ReportDetailsDto>.NotFoundError(
                        $"Report with id: {id} is not found.");
                }

                // Execute the population of filter options
                var optionFactory = ReportOptionFactory
                    .InitializeFactories(_serviceProvider)
                    .GetReportOptionFactory(report?.EntityType ?? EntityType.None);
                if (optionFactory != null)
                {
                    await optionFactory.ExecuteFilterGroupOptionUpdateAsync(report?.ReportFilters);
                }

                return Response<ReportDetailsDto>.Success(report);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while getting report details with id: {id}", id);
                return Response<ReportDetailsDto>.BadRequestError(
                    $"Error while getting report details with id: {id}");
            }
        }

        public async Task<Response<ReportDetailsDto>> CreateReportAsync(ReportCreateDto payload)
        {
            try
            {
                // Validates all fields in the payload
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<ReportDetailsDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.DatabaseIssue));

                // Assign and create the report based on the payload provided
                var commandModel = Mapper.Map<ReportCreateCommandModel>(payload);
                await _reportCreateCommand.ExecuteAsync(commandModel);
                var result = _reportCreateCommand.GetResult();

                // Create the associated report row groups
                var rowGroupCommandModel = Mapper.Map<ReportRowGroupCreateCommandModel>(payload);
                rowGroupCommandModel.ReportId = result.Id;
                await _reportRowGroupCreateCommand.ExecuteAsync(rowGroupCommandModel);
                var rowGroupResult = _reportRowGroupCreateCommand.GetResult();

                return await GetReportAsync(result.Id);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while creating report.");
                return Response<ReportDetailsDto>.BadRequestError(
                    $"Error while creating report.");
            }
        }

        public async Task<Response<ReportDetailsDto>> UpdateReportAsync(Guid id, ReportUpdateDto payload)
        {
            try
            {
                // Validates all fields in the payload
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<ReportDetailsDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.DatabaseIssue));

                // Validate duplicate records on payload
                if (payload.ReportFilters.HasDuplicate(item => item.FieldName) ||
                    payload.ReportColumns.HasDuplicate(item => item.FieldName) ||
                    payload.ReportRowGroups.HasDuplicate(item => item.ReportColumnFieldName))
                {
                    return Response<ReportDetailsDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.DuplicateError));
                }

                // Assign and create the report based on the payload provided
                var commandModel = Mapper.Map<ReportUpdateCommandModel>(payload);
                commandModel.ReportId = id;
                await _reportUpdateCommand.ExecuteAsync(commandModel);
                var result = _reportUpdateCommand.GetResult();

                // Create the associated report row groups
                var rowGroupCommandModel = Mapper.Map<ReportRowGroupCreateCommandModel>(payload);
                rowGroupCommandModel.ReportId = id;
                await _reportRowGroupCreateCommand.ExecuteAsync(rowGroupCommandModel);
                var rowGroupResult = _reportRowGroupCreateCommand.GetResult();

                return await GetReportAsync(result.Id);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while updating report with report id: {id}", id);
                return Response<ReportDetailsDto>.BadRequestError(
                    $"Error while updating report with report id: {id}.");
            }
        }

        public async Task<Response<bool>> DeleteReportAsync(Guid id)
        {
            try
            {
                await _reportDeleteCommand.ExecuteAsync(new ReportDeleteCommandModel {  ReportId = id });
                var result = _reportDeleteCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error on deleting report with id: {id}", id);
                return Response<bool>.BadRequestError(
                    $"Error while deleting report with id: {id}.");
            }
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
