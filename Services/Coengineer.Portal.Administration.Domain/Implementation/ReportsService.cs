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
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IReportColumnsService _reportColumnsService;

        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper,
            IReportColumnsService reportColumnsService)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
            _reportColumnsService = reportColumnsService;
        }

        public override async Task<ServiceEntityResponse<ReportDetailsDto>> GetEntityAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetReportQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ReportDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<ReportDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ReportDetailsDto>(error);
            }
        }

        public override async Task<ServiceCollectionResponse<ReportDto>> GetEntitiesAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetReportsQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<ReportDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ReportDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ReportDto>(error);
            }
        }

        public override async Task<ServiceEntityResponse<ReportDetailsDto>> UpdateEntityAsync(Guid id, ReportUpdateDto payload)
        {
            try
            {
                var queryRequest = new GetReportQuery(_context, id);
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

                var forDeletionReportColumnIds = queryResult.Result.ReportColumns
                    .Where(reportColumn => !payload.ReportColumns.Any(payLoadReportColumn => payLoadReportColumn.Id == reportColumn.Id))
                    .Select(reportColumn => reportColumn.Id)
                    .ToList();

                queryResult.Result.Module = null;
                queryResult.Result.ReportTemplate = null;
                queryResult.Result.ReportColumns = queryResult.Result.ReportColumns.ToList();       // TODO: Replace this
                var report = _mapper.Map(payload, queryResult.Result);
                var updateRequest = new UpdateEntityCommand<Report>(_context, report);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.UpdateEntityError, "report")
                    };
                    return ResponseEntityError<ReportDetailsDto>(error);
                }

                foreach (var reportColumnId in forDeletionReportColumnIds)
                    await _reportColumnsService.DeleteEntityAsync(reportColumnId);

                return ResponseEntity(_mapper.Map<ReportDetailsDto>((await queryRequest.ExecuteQueryAsync()).Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ReportDetailsDto>(error);
            }
        }
    }
}
