using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetEntityAsync(Guid id);

        Task<ServiceCollectionResponse<TimesheetDto>> GetEntitiesAsync(
            Request<TimesheetsCriteria> request);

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

        Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> SearchApprovalQueueAsync(
            Request<TimesheetsCriteria> request);

        Task<ServiceCollectionResponse<TimesheetOverdueDto>> SearchTimesheetOverdueAsync(
            Request<TimesheetsCriteria> request);

        Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(
            Request<TimesheetsCriteria> request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id);
    }
}
