using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetEntityAsync(Guid id);

        Task<ServiceCollectionResponse<TimesheetDto>> GetEntitiesAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetByDateAsync(
            string date,
            Guid? userId = null);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto submitPayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto reopenPayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto approvePayload);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(
            Guid id,
            TimesheetStatusDetailsUpdateDto rejectPayload);

        // TODO(apascual): I think you can adjust all of this by using the criteria given on the timesheets
        // try to leverage it so we will only be using 1 lists
        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> SearchApprovalQueueAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceCollectionResponse<TimesheetOverdueDto>> SearchTimesheetOverdueAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(
            DbRequest<TimesheetsCriteria> request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id);
    }
}
