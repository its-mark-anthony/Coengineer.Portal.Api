using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffForApprovalQuery : DbQueryBase<Timeoff>
    {
        private readonly Guid _timeoffId;
        private readonly int _approvalOrderNumber;
        private readonly TimeoffDbContext _context;

        public GetTimeoffForApprovalQuery(
            TimeoffDbContext context,
            int approvalOrderNumber,
            Guid timeoffId)
        {
            _timeoffId = timeoffId;
            _approvalOrderNumber = approvalOrderNumber;
            _context = context;
        }

        protected async override Task<Timeoff> PerformQueryAsync()
        {
            return await _context.Timeoffs
                .AsNoTracking()
                .FirstOrDefaultAsync(timeoff => timeoff.Id == _timeoffId
                    && timeoff.ApprovalSequenceNumber == _approvalOrderNumber
                    && timeoff.Status == (int)ApprovalStatus.WaitingForApproval);
        }
    }
}
