using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetApprovalHistoryService : EntityService, ITimesheetApprovalHistoryService
    {
        private readonly TimesheetsDbContext _context;
        private readonly IMapper _mapper;

        public TimesheetApprovalHistoryService(TimesheetsDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> CreateTimesheetApprovalHistoryAsync(TimesheetApprovalHistoryCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<TimesheetApprovalHistory>(createEntity);
                var createRequest = new CreateTimesheetApprovalHistoryCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(TimesheetResource.TimesheetApprovalHistoryCreationError) };
                    return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
                }

                return ResponseEntity(_mapper.Map<TimesheetApprovalHistoryDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TimesheetApprovalHistoryDto>(error);
            }
        }
    }
}
