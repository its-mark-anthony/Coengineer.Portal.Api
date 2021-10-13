using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetService : IEntityServiceBase
    {
        Task<Response<TimesheetDto>> GetTimesheetAsync(Guid id);

        Task<Response<List<TimesheetDto>>> GetTimesheetsAsync(
            Request<TimesheetsCriteria> request);

        Task<Response<TimesheetDto>> GetUserTimesheetByDateAsync(
            string date,
            Guid? userId = null);

        Task<Response<List<TimesheetDto>>> SearchTimesheetOverdueAsync(
            Request<TimesheetOverduesCriteria> request);

        Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(
            Request<TimesheetsCriteria> request);

        Task<Response<TimesheetDto>> CloneTimesheetAsync(
            Guid id,
            string dateString);

        Task<Response<TimesheetDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload);

        //Task<Response<TimesheetDetailsDto>> SubmitTimesheetAsync(
        //    Guid id,
        //    TimesheetStatusDetailsUpdateDto submitPayload);

        //Task<Response<TimesheetDetailsDto>> ReopenTimesheetAsync(
        //    Guid id,
        //    TimesheetStatusDetailsUpdateDto reopenPayload);

        //Task<Response<TimesheetDetailsDto>> ApproveTimesheetAsync(
        //    Guid id,
        //    TimesheetStatusDetailsUpdateDto approvePayload);

        //Task<Response<List<TimesheetDetailsDto>>> ApproveBulkTimesheetAsync(
        //    TimesheetBulkApproveDto bulkApproveDetails);

        //Task<Response<TimesheetDetailsDto>> RejectTimesheetAsync(
        //    Guid id,
        //    TimesheetStatusDetailsUpdateDto rejectPayload);

        //Task<Response<List<TimesheetDetailsDto>>> RejectBulkTimesheetAsync(
        //    TimesheetBulkRejectDto bulkRejectPayload);

        //Task<Response<List<TimesheetApprovalQueueDto>>> SearchApprovalQueueAsync(
        //    Request<TimesheetsCriteria> request);
    }
}
