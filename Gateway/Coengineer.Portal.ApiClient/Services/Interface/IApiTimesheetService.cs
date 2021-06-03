using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService
    {
        Task<Response<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<Response<TimesheetDetailsDto>> GetTimesheetByDateAsync(string date);

        Task<Response<TimesheetDetailsDto>> GetUserTimesheetWeekRangeAsync(
            Guid userId,
            string date);

        Task<Response<List<TimesheetDto>>> SearchTimesheetsAsync(
            TimesheetsCriteriaDto request,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id, TimesheetStatusUpdateDto payload);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, TimesheetStatusUpdateDto reopenPayload);

        [Obsolete("Use the ApprovalPathsController")]
        Task<Response<ApprovalPathDetailsDto>> GetTimesheetApprovalPathAsync();

        Task<Response<List<TimesheetOverdueDto>>> SearchTimesheetOverdueAsync(
            TimesheetsCriteria request);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<TimesheetDetailsDto>> ApproveTimesheetAsync(Guid id, TimesheetStatusUpdateDto approveInfo);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<TimesheetDetailsDto>> RejectTimesheetAsync(Guid id, TimesheetStatusUpdateDto rejectInfo);

         Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(TimesheetsCriteria request);

        Task<Response<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id);
    }
}
