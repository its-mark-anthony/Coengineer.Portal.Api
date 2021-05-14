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
            TimesheetsCriteria request,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload);

        Task<Response<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id, TimesheetStatusUpdateDto payload);

        Task<Response<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, TimesheetStatusUpdateDto reopenPayload);

        Task<Response<ApprovalPathDetailsDto>> GetTimesheetApprovalPathAsync();

        Task<Response<List<TimesheetApprovalQueueDto>>> SearchTimesheetApprovalQueueAsync(
            TimesheetsCriteria request,
            bool summaryOnly = false);

        Task<Response<List<TimesheetOverdueDto>>> SearchTimesheetOverdueAsync(
            TimesheetsCriteria request);

        Task<Response<TimesheetDetailsDto>> ApproveTimesheetAsync(Guid id, TimesheetStatusUpdateDto approveInfo);

        Task<Response<List<TimesheetDetailsDto>>> ApproveBulkTimesheetAsync(TimesheetBulkStatusUpdateDto approvalBulkInfo);

        Task<Response<TimesheetDetailsDto>> RejectTimesheetAsync(Guid id, TimesheetStatusUpdateDto rejectInfo);

        Task<Response<List<TimesheetDetailsDto>>> RejectBulkTimesheetAsync(TimesheetBulkStatusUpdateDto approvalBulkInfo);

        Task<Response<TimesheetStatisticsDto>> GetApprovalStatisticsAsync();

        Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(TimesheetsCriteria request);

        Task<Response<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id);
    }
}
