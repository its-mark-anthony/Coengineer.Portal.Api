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
    public class ReportsService : EntityService, IReportsService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IReportColumnsService _reportColumnsService;

        public ReportsService(
            AdministrationDbContext context,
            IMapper mapper,
            IReportColumnsService reportColumnsService)
        {
            _context = context;
            _mapper = mapper;
            _reportColumnsService = reportColumnsService;
        }

        public async Task<ServiceEntityResponse<ReportDto>> CreateReportAsync(ReportCreateDto payload)
        {
            try
            {
                var entity = _mapper.Map<Report>(payload);
                entity.OwnerUserId = UserContext.GetInstance().UserId;

                var createRequest = new CreateReportCommand(_context, entity);
                var createResult = await createRequest.ExecuteAsync();
                if (createResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.CreateEntityError, "report")
                    };
                    return ResponseEntityError<ReportDto>(error);
                }

                return ResponseEntity(_mapper.Map<ReportDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ReportDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ReportDto>> DeleteReportAsync(Guid id)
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
                    return ResponseEntityError<ReportDto>(error);
                }

                var deleteRequest = new DeleteReportCommand(_context, queryResult.Result);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.EntityDeleteError, "report")
                    };
                    return ResponseEntityError<ReportDto>(error);
                }

                return ResponseEntity(_mapper.Map<ReportDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ReportDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ReportDto>> GetReportAsync(Guid id)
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
                    return ResponseEntityError<ReportDto>(error);
                }

                return ResponseEntity(_mapper.Map<ReportDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ReportDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ReportDto>> GetReportsAsync(DbRequest request)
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

        public async Task<ServiceEntityResponse<ReportDto>> UpdateReportAsync(Guid id, ReportUpdateDto payload)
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
                    return ResponseEntityError<ReportDto>(error);
                }

                var forDeletionReportColumnIds = queryResult.Result.ReportColumns
                    .Where(reportColumn => !payload.ReportColumns.Any(payLoadReportColumn => payLoadReportColumn.Id == reportColumn.Id))
                    .Select(reportColumn => reportColumn.Id)
                    .ToList();

                queryResult.Result.ReportColumns = queryResult.Result.ReportColumns.ToList();       // TODO: Replace this
                var report = _mapper.Map(payload, queryResult.Result);
                var updateRequest = new UpdateReportCommand(_context, report);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.EntityUpdateError, "report")
                    };
                    return ResponseEntityError<ReportDto>(error);
                }

                foreach (var reportColumnId in forDeletionReportColumnIds)
                    await _reportColumnsService.DeleteReportColumnAsync(reportColumnId);

                return ResponseEntity(_mapper.Map<ReportDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ReportDto>(error);
            }
        }
    }
}
