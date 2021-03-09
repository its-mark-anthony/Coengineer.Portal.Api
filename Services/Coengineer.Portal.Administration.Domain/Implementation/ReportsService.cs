using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class ReportsService
        : EntityServiceBase<AdministrationDbContext>, IReportsService
    {
        private readonly IReportColumnsService _reportColumnsService;
        private readonly IReportFilterColumnGroupService _reportFilterColumnGroupService;
        private readonly IReportFilterService _reportFilterService;

        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper,
            IReportColumnsService reportColumnsService,
            IReportFilterColumnGroupService reportFilterColumnGroupService,
            IReportFilterService reportFilterService)
                : base(context, mapper)
        {
            _reportColumnsService = reportColumnsService;
            _reportFilterColumnGroupService = reportFilterColumnGroupService;
            _reportFilterService = reportFilterService;
        }

        public async Task<ServiceEntityResponse<ReportDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<ReportsCriteria>(new ReportsCriteria()
            {
                Id = id,
                IncludeUser = true,
                IncludeModule = true,
                IncludeModuleTemplate = true,
                IncludeColumns = true,
                IncludeFilterColumns = true,
                IncludeRowGroups = true,
                SortColumnFilterGroups = true,
                SortColumns = true,
                SortFilterColumns = true,
                SortRowGroups = true
            });
            var queryRequest = new GetReportsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            var report = queryResult.Result.FirstOrDefault();
            return ResponseEntity(Mapper.Map<ReportDetailsDto>(report));
        }

        public async Task<ServiceCollectionResponse<ReportDto>> GetEntitiesAsync(
            DbRequest<ReportsCriteria> request)
        {
            request.Criteria.IncludeUser = true;
            request.Criteria.IncludeModule = true;
            request.Criteria.IncludeModuleTemplate = true;
            request.Criteria.IncludeColumns = true;
            request.Criteria.IncludeFilterColumns = true;
            request.Criteria.IncludeRowGroups = true;
            request.Criteria.SortColumnFilterGroups = true;
            request.Criteria.SortColumns = true;
            request.Criteria.SortFilterColumns = true;
            request.Criteria.SortRowGroups = true;

            var queryRequest = new GetReportsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ReportDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<ReportDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<ReportDetailsDto>> CreateEntityAsync(ReportCreateDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ReportDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var createPayload = Mapper.Map<Report>(payload);
            createPayload.ReportColumns = null;
            createPayload.ReportRowGroups = null;

            var createRequest = new CreateEntitiesCommand<Report>(DbContext, createPayload);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            var report = createResult.Result.FirstOrDefault();
            var columns = await SaveReportColumns(report.Id, payload.ReportColumns);
            var rowGroups = await SaveReportRowGroup(report.Id, columns, payload.ReportRowGroups);

            var mappedEntity = Mapper.Map<ReportDetailsDto>(report);
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<ReportDetailsDto>> UpdateEntityAsync(Guid id, ReportUpdateDto payload)
        {
            var request = new DbRequest<ReportsCriteria>(new ReportsCriteria()
            {
                Id = id,
                IncludeColumns = true,
                IncludeFilterColumns = true,
                IncludeRowGroups = true
            });
            var queryRequest = new GetReportsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            if (queryResult.Result.IsNullOrEmpty())
                return ResponseUnprocessableEntity<ReportDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

            var queryReport = queryResult.Result.FirstOrDefault();
            var removedReportFilterColumnGroups = queryReport.ReportFilterColumnGroups
                .Where(reportFilterColumnGroup => !payload.ReportFilterColumnGroups
                    .Any(payloadReportFilterColumnGroup => payloadReportFilterColumnGroup.Id == reportFilterColumnGroup.Id))
                .ToArray();

            var removedReportFilters = new List<ReportFilter>();
            foreach (var reportFilterColumnGroup in queryReport.ReportFilterColumnGroups)
            {
                if (removedReportFilterColumnGroups.Any(removedFilterGroup => removedFilterGroup.Id == reportFilterColumnGroup.Id))
                    continue;

                var payloadReportFilterColumnGroup = payload.ReportFilterColumnGroups
                    .FirstOrDefault(payloadReportFilterColumnGroup => payloadReportFilterColumnGroup.Id == reportFilterColumnGroup.Id);
                if (payloadReportFilterColumnGroup == null)
                    removedReportFilters.AddRange(reportFilterColumnGroup.ReportFilters);
                else
                {
                    removedReportFilters.AddRange(reportFilterColumnGroup.ReportFilters
                        .Where(reportFilter => !payloadReportFilterColumnGroup.ReportFilters
                            .Any(payloadReportFilter => payloadReportFilter.Id == reportFilter.Id)));
                }
            }

            if (!queryReport.ReportRowGroups.IsNullOrEmpty())
            {
                var oldEntities = queryReport.ReportRowGroups
                    .Select(rowGroup =>
                    {
                        rowGroup.ReportColumn = null;
                        return rowGroup;
                    })
                    .ToArray();
                var deleteRowGroupsCommand = new DeleteEntitiesCommand<ReportRowGroup>(
                    DbContext,
                    oldEntities);
                var deleteRowGroupsResponse = await deleteRowGroupsCommand.ExecuteAsync();
                if (deleteRowGroupsResponse.Failed)
                    return null;
            }
            if (!queryReport.ReportColumns.IsNullOrEmpty())
            {
                var deleteReportColumnsCommand = new DeleteEntitiesCommand<ReportColumn>(
                    DbContext,
                    queryReport.ReportColumns.ToArray());
                var deleteReportColumnsResponse = await deleteReportColumnsCommand.ExecuteAsync();
                if (deleteReportColumnsResponse.Failed)
                    return null;
            }

            var deleteReportFiltersCommand = new DeleteEntitiesCommand<ReportFilter>(
                DbContext, removedReportFilters.ToArray());
            var deleteReportFiltersResponse = await deleteReportFiltersCommand.ExecuteAsync();
            if (deleteReportFiltersResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteReportFiltersResponse.ErrorMessage
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            var deleteReportFilterGroupsCommand = new DeleteEntitiesCommand<ReportFilterColumnGroup>(
                DbContext, removedReportFilterColumnGroups.ToArray());
            var deleteReportFilterGroupsResponse = await deleteReportFilterGroupsCommand.ExecuteAsync();
            if (deleteReportFilterGroupsResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteReportFilterGroupsResponse.ErrorMessage
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            queryReport.ReportColumns = queryReport.ReportColumns.ToList();
            queryReport.ReportRowGroups = queryReport.ReportRowGroups.ToList();
            queryReport.ReportFilterColumnGroups = queryReport.ReportFilterColumnGroups.ToList();
            var report = Mapper.Map(payload, queryReport);
            report.ReportColumns = null;
            report.ReportRowGroups = null;
            var updateRequest = new UpdateEntitiesCommand<Report>(DbContext, report);
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.UpdateEntityError, "report")
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            var columns = await SaveReportColumns(id, payload.ReportColumns);
            var rowGroups = await SaveReportRowGroup(id, columns, payload.ReportRowGroups);

            return ResponseEntity(Mapper.Map<ReportDetailsDto>(updateResult.Result.FirstOrDefault()));
        }

        public async Task<ServiceEntityResponse<ReportDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var request = new DbRequest<ReportsCriteria>(new ReportsCriteria() { Id = id });
            var query = new GetReportsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ReportDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<Report>(DbContext, getResponse.Result.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<ReportDetailsDto>(deleteResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        private async Task<IEnumerable<ReportColumn>> SaveReportColumns(
            Guid reportId,
            IEnumerable<ReportColumnSaveDto> columnPayloads)
        {
            var displayOrder = 0;
            var columns = Mapper.Map<IEnumerable<ReportColumn>>(columnPayloads);
            columns = columns
                .Select(reportColumn =>
                {
                    reportColumn.ReportId = reportId;
                    reportColumn.DisplayOrder = ++displayOrder;
                    return reportColumn;
                });
            var createCommand = new CreateEntitiesCommand<ReportColumn>(DbContext, columns.ToArray());
            var createResponse = await createCommand.ExecuteAsync();
            if (!createResponse.Failed)
                return createResponse.Result;

            return null;
        }

        private async Task<IEnumerable<ReportRowGroup>> SaveReportRowGroup(
            Guid reportId,
            IEnumerable<ReportColumn> reportColumns,
            IEnumerable<ReportRowGroupSaveDto> rowGroupPayloads)
        {
            if (reportColumns.IsNullOrEmpty())
                return null;

            var displayOrder = 0;
            var forCreationRowGroups = new List<ReportRowGroup>();
            foreach (var rowGroup in rowGroupPayloads)
            {
                var reportColumn = reportColumns
                    .FirstOrDefault(reportColumn => reportColumn.ColumnId == rowGroup.ColumnId);
                if (reportColumn == null)
                    continue;

                var rowGroupEntity = Mapper.Map<ReportRowGroup>(rowGroup);
                rowGroupEntity.ReportId = reportId;
                rowGroupEntity.DisplayOrder = ++displayOrder;
                rowGroupEntity.ReportColumnId = reportColumn.Id;
                forCreationRowGroups.Add(rowGroupEntity);
            }

            var createRowGroupsCommand = new CreateEntitiesCommand<ReportRowGroup>(
                DbContext,
                forCreationRowGroups.ToArray());
            var createRowGroupsResponse = await createRowGroupsCommand.ExecuteAsync();
            if (!createRowGroupsResponse.Failed)
                return createRowGroupsResponse.Result;

            return null;
        }

        public async Task<ServiceCollectionResponse<ModuleTemplateDto>> GetModuleTemplatesAsync(
            DbRequest<ModuleTemplatesCriteria> request)
        {
            var query = new GetModuleTemplatesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ModuleTemplateDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<ModuleTemplateDto>>(response.Result), response.TotalCount);
        }
    }
}
