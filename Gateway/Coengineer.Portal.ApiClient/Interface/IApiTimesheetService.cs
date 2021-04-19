using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(string date);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetWeekRangeAsync(
            Guid userId,
            string date);

        Task<ServiceCollectionResponse<TimesheetDto>> SearchTimesheetsAsync(
            TimesheetsCriteria request,
            Paging paging,
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id, TimesheetStatusUpdateDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, TimesheetStatusUpdateDto reopenPayload);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetTimesheetApprovalPathAsync();

        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> SearchTimesheetApprovalQueueAsync(
            TimesheetApprovalsCriteria request,
            Paging paging);

        Task<ServiceCollectionResponse<TimesheetOverdueDto>> SearchTimesheetOverdueAsync(
            TimesheetsCriteria request,
            Paging paging);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(Guid id, TimesheetStatusUpdateDto approveInfo);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(Guid id, TimesheetStatusUpdateDto rejectInfo);

        Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync();

        Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(TimesheetsCriteria request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id);
    }
}
