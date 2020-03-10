using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.Service
{
    public class TimesheetService : EntityService, ITimesheetService
    {
        private readonly TimesheetsDbContext _context;
        private readonly IMapper _mapper;

        public TimesheetService(
            TimesheetsDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheet(Guid id)
        {
            try
            {

                var queryRequest = new GetTimesheetQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = "Database Issue" };
                    return ResponseEntityError<TimesheetDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheets(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTimesheetsQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = "Database Issue" };
                    return ResponseCollectionError<TimesheetDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TimesheetDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TimesheetDto>(error);
            }
        }
    }
}
