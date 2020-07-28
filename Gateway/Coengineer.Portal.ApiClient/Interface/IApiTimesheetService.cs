using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimesheetService
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDate(string date);

        Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetTimesheetsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id, TimesheetStatusUpdateDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, TimesheetStatusUpdateDto reopenPayload);

        Task<ServiceEntityResponse<ApprovalPathDto>> GetTimesheetApprovalPathAsync();

        Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetTimesheetApprovalQueueSummaryAsync(DbRequest request);

        Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetTimesheetApprovalQueueAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(Guid id, TimesheetStatusUpdateDto approveInfo);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(Guid id, TimesheetStatusUpdateDto rejectInfo);

        Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(string query);
    }
}
