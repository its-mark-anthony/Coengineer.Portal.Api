using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;
using System.Linq;

namespace Coengineer.Portal.Administration
{
    public class ReportsService
        : EntityServiceBase<AdministrationDbContext,
            Report,
            ReportDto,
            ReportDetailsDto,
            ReportCreateDto,
            ReportUpdateDto>, IReportsService
    {
        private readonly IReportColumnGroupService _reportColumnGroupService;
        private readonly IReportColumnsService _reportColumnsService;
        private readonly IReportFilterColumnGroupService _reportFilterColumnGroupService;
        private readonly IReportFilterService _reportFilterService;

        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper,
            IReportColumnGroupService reportColumnGroupService,
            IReportColumnsService reportColumnsService,
            IReportFilterColumnGroupService reportFilterColumnGroupService,
            IReportFilterService reportFilterService)
                : base(context, mapper)
        {
            _reportColumnGroupService = reportColumnGroupService;
            _reportColumnsService = reportColumnsService;
            _reportFilterColumnGroupService = reportFilterColumnGroupService;
            _reportFilterService = reportFilterService;
        }

        public override async Task<ServiceEntityResponse<ReportDetailsDto>> GetEntityAsync(Guid id)
        {
            var criteria = new ReportCriteria()
            {
                Id = id
            };
            var queryRequest = new GetReportQuery(DbContext, criteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<ReportDetailsDto>(queryResult.Result));
        }

        public override async Task<ServiceCollectionResponse<ReportDto>> GetEntitiesAsync(DbRequest request)
        {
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

        public override async Task<ServiceEntityResponse<ReportDetailsDto>> UpdateEntityAsync(Guid id, ReportUpdateDto payload)
        {
            var queryRequest = new GetReportQuery(DbContext, new ReportCriteria() { Id = id });
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ReportDetailsDto>(error);
            }

            if (queryResult.Result == null)
                return ResponseUnprocessableEntity<ReportDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

            var forDeletionReportColumnGroupIds = queryResult.Result.ReportColumnGroups
                .Where(reportColumnGroup => !payload.ReportColumnGroups
                    .Any(payloadReportColumnGroup => payloadReportColumnGroup.Id == reportColumnGroup.Id))
                .Select(reportColumnGroup => reportColumnGroup.Id)
                .ToList();

            var forDeletionReportColumnIds = new List<Guid>();
            foreach (var reportColumnGroup in queryResult.Result.ReportColumnGroups)
            {
                if (forDeletionReportColumnGroupIds.Contains(reportColumnGroup.Id))
                    continue;

                var payloadReportColumnGroup = payload.ReportColumnGroups
                    .FirstOrDefault(payloadReportColumnGroup => payloadReportColumnGroup.Id == reportColumnGroup.Id);
                if (payloadReportColumnGroup == null)
                    continue;

                forDeletionReportColumnIds.AddRange(reportColumnGroup.ReportColumns
                    .Where(reportColumn => !payloadReportColumnGroup.ReportColumns
                        .Any(payloadReportColumn => payloadReportColumn.Id == reportColumn.Id))
                    .Select(reportColumn => reportColumn.Id));
            }

            var forDeletionReportFilterColumnGroupIds = queryResult.Result.ReportFilterColumnGroups
                .Where(reportFilterColumnGroup => !payload.ReportFilterColumnGroups
                    .Any(payloadReportFilterColumnGroup => payloadReportFilterColumnGroup.Id == reportFilterColumnGroup.Id))
                .Select(reportFilterColumnGroup => reportFilterColumnGroup.Id)
                .ToList();

            var forDeletionReportFilterIds = new List<Guid>();
            foreach (var reportFilterColumnGroup in queryResult.Result.ReportFilterColumnGroups)
            {
                if (forDeletionReportFilterIds.Contains(reportFilterColumnGroup.Id))
                    continue;

                var payloadReportFilterColumnGroup = payload.ReportFilterColumnGroups
                    .FirstOrDefault(payloadReportFilterColumnGroup => payloadReportFilterColumnGroup.Id == reportFilterColumnGroup.Id);
                if (payloadReportFilterColumnGroup == null)
                    continue;

                forDeletionReportFilterIds.AddRange(reportFilterColumnGroup.ReportFilters
                    .Where(reportFilter => !payloadReportFilterColumnGroup.ReportFilters
                        .Any(payloadReportFilter => payloadReportFilter.Id == reportFilter.Id))
                    .Select(reportFilter => reportFilter.Id));
            }

            queryResult.Result.Module = null;
            queryResult.Result.ModuleTemplate = null;
            // TODO: Replace ToList()
            queryResult.Result.ReportColumnGroups = queryResult.Result.ReportColumnGroups.ToList();
            queryResult.Result.ReportFilterColumnGroups = queryResult.Result.ReportFilterColumnGroups.ToList();
            var report = Mapper.Map(payload, queryResult.Result);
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

            foreach(var reportColumnGroupId in forDeletionReportColumnGroupIds)
                await _reportColumnGroupService.DeleteEntityAsync(reportColumnGroupId);

            foreach (var reportColumnId in forDeletionReportColumnIds)
                await _reportColumnsService.DeleteEntityAsync(reportColumnId);

            foreach (var reportFilterColumnGroupId in forDeletionReportFilterColumnGroupIds)
                await _reportFilterColumnGroupService.DeleteEntityAsync(reportFilterColumnGroupId);

            foreach (var reportFilterId in forDeletionReportFilterIds)
                await _reportFilterService.DeleteEntityAsync(reportFilterId);

            return ResponseEntity(Mapper.Map<ReportDetailsDto>((await queryRequest.ExecuteQueryAsync()).Result));
        }
    }
}
