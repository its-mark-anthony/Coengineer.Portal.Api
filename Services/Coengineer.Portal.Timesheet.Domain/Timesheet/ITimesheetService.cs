using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetTimesheetsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAdminAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(string date);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, TimesheetReopenDto reopenPayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(Guid id, TimesheetApproveDto approvePayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(Guid id, TimesheetRejectDto rejectPayload);

        Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetApprovalQueueSummaryAsync(DbRequest request, ApprovalPathSummaryListDto payload);

        Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetApprovalQueueAsync(DbRequest request, ApprovalPathSummaryListDto payload);
    }
}
