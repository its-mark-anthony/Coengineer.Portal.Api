using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityServiceBase<
        TimesheetDbContext,
        DataLayer.Timesheet,
        TimesheetDto,
        TimesheetDetailsDto,
        TimesheetSaveDto,
        TimesheetSaveDto>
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

        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueSummaryAsync(
            DbRequest request,
            ApprovalPathSummaryListDto payload);

        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetApprovalQueueAsync(
            DbRequest request,
            ApprovalPathSummaryListDto payload);

        Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId,
            DbRequest request,
            ApprovalPathSummaryListDto pathSummaryList);

        Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(
            TimesheetCriteria request);
    }
}
