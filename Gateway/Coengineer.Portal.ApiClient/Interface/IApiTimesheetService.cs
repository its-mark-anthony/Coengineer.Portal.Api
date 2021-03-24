using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(string date);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetWeekRangeAsync(
            Guid userId,
            string date);

        Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync(
            DbRequest<TimesheetsCriteria> request, 
            ApiRequester requester = ApiRequester.Secured);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id, TimesheetStatusUpdateDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, TimesheetStatusUpdateDto reopenPayload);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetTimesheetApprovalPathAsync();

        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetTimesheetApprovalQueueSummaryAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetTimesheetApprovalQueueAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceCollectionResponse<TimesheetOverdueDto>> GetTimesheetOverdueAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(Guid id, TimesheetStatusUpdateDto approveInfo);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(Guid id, TimesheetStatusUpdateDto rejectInfo);

        Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync();

        Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(TimesheetsCriteria request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id);
    }
}
