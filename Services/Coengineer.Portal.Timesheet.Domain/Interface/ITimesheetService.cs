using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityServiceBase<
        TimesheetDbContext,
        DataLayer.Timesheet,
        TimesheetDto,
        TimesheetDetailsDto,
        TimesheetSaveDto,
        TimesheetSaveDto,
        TimesheetsCriteria>
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(
            string date);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto submitPayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto reopenPayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(
            Guid id,
            TimesheetApproveDto approvePayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(
            Guid id,
            TimesheetRejectDto rejectPayload);

        // TODO(apascual): I think you can adjust all of this by using the criteria given on the timesheets
        // try to leverage it so we will only be using 1 lists
        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueSummaryAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload);

        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload);

        Task<ServiceCollectionResponse<TimesheetUnsubmittedDto>> GetApprovalUnsubmittedAsync(
            DbRequest<TimesheetsCriteria> request,
            ApprovalPathSummaryListDto payload);

        Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId,
            ApprovalPathSummaryListDto pathSummaryList);

        Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetAsync(
            Guid id,
            Guid userId);
    }
}
