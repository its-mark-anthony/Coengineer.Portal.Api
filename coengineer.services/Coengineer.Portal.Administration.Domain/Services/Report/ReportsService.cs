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

namespace Coengineer.Portal.Administration.Domain
{
    public class ReportsService
        : EntityServiceBase<AdministrationDbContext>, IReportsService
    {
        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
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
            return Response<ReportDetailsDto>.Success(Mapper.Map<ReportDetailsDto>(report));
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
    }
}
