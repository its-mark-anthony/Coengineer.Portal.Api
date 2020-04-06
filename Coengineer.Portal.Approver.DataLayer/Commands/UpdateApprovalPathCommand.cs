using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class UpdateApprovalPathCommand : DbCommandBase<ApprovalPath>
    {
        private readonly Guid _payloadId;
        private readonly ApprovalPath _payload;
        private readonly IMapper _mapper;
        private readonly ApproversDbContext _context;

        public UpdateApprovalPathCommand(Guid payloadId, ApprovalPath payload, IMapper mapper, ApproversDbContext context)
        {
            _payloadId = payloadId;
            _payload = payload;
            _mapper = mapper;
            _context = context;
        }

        protected async override Task<DbResult<ApprovalPath>> PerformCommandAsync()
        {
            var entityForUpdate = _context.ApprovalPaths.FirstOrDefault(approvalPath => !approvalPath.IsDeleted && approvalPath.Id == _payloadId);
            entityForUpdate = _mapper.Map<ApprovalPath>(_payload);

            var updateResult = _context.ApprovalPaths.Update(entityForUpdate);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<ApprovalPath>.Error(Resources.ApprovalPathUpdateError);

            return DbResult<ApprovalPath>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
