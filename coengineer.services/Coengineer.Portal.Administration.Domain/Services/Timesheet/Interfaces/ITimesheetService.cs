using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface ITimesheetService : IEntityServiceBase
    {
        Task<Response<TimesheetDto>> GetTimesheetAsync(Guid id);

        Task<Response<List<TimesheetDto>>> GetTimesheetsAsync(
            Request<TimesheetsCriteria> request);

        Task<Response<TimesheetDto>> GetUserTimesheetByDateAsync(
            string date,
            Guid? userId = null);

        Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(
            Request<TimesheetsCriteria> request);

        Task<Response<TimesheetDto>> CloneTimesheetAsync(
            Guid id,
            string dateString);

        Task<Response<TimesheetDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload);

        Task<Response<List<TimesheetDto>>> GetOverdueTimesheetAsync(
            Request<TimesheetOverduesCriteria> request);

        Task<Response<List<TimesheetStatusDto>>> GetTimesheetStatusMonthAsync(
            TimesheetStatusCriteriaDto criteria);
    }
}
