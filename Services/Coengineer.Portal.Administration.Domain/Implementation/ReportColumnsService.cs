using System;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Administration.DataLayer.Queries;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class ReportColumnsService : EntityService, IReportColumnsService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ReportColumnsService(AdministrationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ReportColumnDto>> DeleteReportColumnAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetReportColumnQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ReportColumnDto>(error);
                }

                var deleteRequest = new DeleteReportColumnCommand(_context, queryResult.Result);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.EntityDeleteError, "report-column")
                    };
                    return ResponseEntityError<ReportColumnDto>(error);
                }

                return ResponseEntity(_mapper.Map<ReportColumnDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ReportColumnDto>(error);
            }
        }
    }
}
