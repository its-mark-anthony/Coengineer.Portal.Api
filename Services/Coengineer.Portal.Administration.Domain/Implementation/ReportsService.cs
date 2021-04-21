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
        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
        }

        public async Task<Response<ReportDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new Request<ReportsCriteria>(new ReportsCriteria()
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
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<ReportDetailsDto>.BadRequestError(error);
            }

            var report = queryResult.Data.FirstOrDefault();
            return Response<ReportDetailsDto>.Success(Mapper.Map<ReportDetailsDto>(report));
        }

        public async Task<Response<List<ReportDto>>> GetEntitiesAsync(
            Request<ReportsCriteria> request)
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
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<ReportDto>>.BadRequestError(error);
            }

            return Response<List<ReportDto>>.Success(
                Mapper.Map<List<ReportDto>>(queryResult.Data), queryResult.TotalCount);
        }

        public async Task<Response<ReportDetailsDto>> CreateEntityAsync(ReportCreateDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<ReportDetailsDto>.UnprocessableEntityError(error);
            }

            var createPayload = Mapper.Map<Report>(payload);
            createPayload.ReportColumns = null;
            createPayload.ReportRowGroups = null;

            var createRequest = new CreateEntitiesCommand<Report>(DbContext, createPayload);
            var createResult = await createRequest.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return Response<ReportDetailsDto>.BadRequestError(error);
            }

            var report = createResult.Data.FirstOrDefault();
            var columns = await SaveReportColumns(report.Id, payload.ReportColumns);
            var rowGroups = await SaveReportRowGroup(report.Id, columns, payload.ReportRowGroups);

            var mappedEntity = Mapper.Map<ReportDetailsDto>(report);
            return Response<ReportDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ReportDetailsDto>> UpdateEntityAsync(Guid id, ReportUpdateDto payload)
        {
            var request = new Request<ReportsCriteria>(new ReportsCriteria()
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
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<ReportDetailsDto>.BadRequestError(error);
            }
            if (queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ReportDetailsDto>.UnprocessableEntityError(error);
            }

            var queryReport = queryResult.Data.FirstOrDefault();
            var removedReportFilterColumnGroups = queryReport.ReportFilterColumnGroups
                .Where(reportFilterColumnGroup => !payload.ReportFilterColumnGroups
                    .Any(payloadReportFilterColumnGroup => payloadReportFilterColumnGroup.Id == reportFilterColumnGroup.Id))
                .ToList();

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
            if (!removedReportFilters.IsNullOrEmpty())
            {
                removedReportFilters.ForEach(removedReportFilter => removedReportFilter.Column = null);
                var deleteReportFiltersCommand = new DeleteEntitiesCommand<ReportFilter>(
                    DbContext, removedReportFilters.ToArray());
                var deleteReportFiltersResponse = await deleteReportFiltersCommand.ExecuteAsync();
                if (deleteReportFiltersResponse.Failed)
                    return null;
            }
            if (!removedReportFilterColumnGroups.IsNullOrEmpty())
            {
                removedReportFilterColumnGroups.ForEach(filterColumnGroup => filterColumnGroup.ReportFilters = null);
                var deleteReportFilterGroupsCommand = new DeleteEntitiesCommand<ReportFilterColumnGroup>(
                    DbContext, removedReportFilterColumnGroups.ToArray());
                var deleteReportFilterGroupsResponse = await deleteReportFilterGroupsCommand.ExecuteAsync();
                if (deleteReportFilterGroupsResponse.Failed)
                    return null;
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
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.UpdateEntityError, "report")
                };
                return Response<ReportDetailsDto>.BadRequestError(error);
            }

            var columns = await SaveReportColumns(id, payload.ReportColumns);
            var rowGroups = await SaveReportRowGroup(id, columns, payload.ReportRowGroups);

            return Response<ReportDetailsDto>.Success(
                Mapper.Map<ReportDetailsDto>(updateResult.Data.FirstOrDefault()));
        }

        public async Task<Response<ReportDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var request = new Request<ReportsCriteria>(new ReportsCriteria() { Id = id });
            var query = new GetReportsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<ReportDetailsDto>.BadRequestError(error);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ReportDetailsDto>.UnprocessableEntityError(error);
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<Report>(DbContext, getResponse.Data.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return Response<ReportDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ReportDetailsDto>(deleteResponse.Data.FirstOrDefault());
            return Response<ReportDetailsDto>.Success(mappedEntity);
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
                return createResponse.Data;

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
                return createRowGroupsResponse.Data;

            return null;
        }

        public async Task<Response<List<ModuleTemplateDto>>> GetModuleTemplatesAsync(
            Request<ModuleTemplatesCriteria> request)
        {
            var query = new GetModuleTemplatesQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<ModuleTemplateDto>>.BadRequestError(error);
            }

            return Response<List<ModuleTemplateDto>>.Success(
                Mapper.Map<List<ModuleTemplateDto>>(response.Data), response.TotalCount);
        }
    }
}
