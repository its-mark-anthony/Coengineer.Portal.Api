using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class UpdateApproverCommand : DbCommandBase<Approver>
    {
        private readonly Guid _payloadId;
        private readonly Approver _payload;
        private readonly IMapper _mapper;
        private readonly ApproversDbContext _context;

        public UpdateApproverCommand(Guid payloadId, Approver payload, IMapper mapper, ApproversDbContext context)
        {
            _payloadId = payloadId;
            _payload = payload;
            _mapper = mapper;
            _context = context;
        }

        protected async override Task<DbResult<Approver>> PerformCommandAsync()
        {
            var entityForUpdate = _context.Approvers.FirstOrDefault(approver => !approver.IsDeleted && approver.Id == _payloadId);
            entityForUpdate = _mapper.Map<Approver>(_payload);

            var updateResult = _context.Approvers.Update(entityForUpdate);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
                return DbResult<Approver>.Error(Resources.ApproverUpdateError);

            return DbResult<Approver>.Success(updateResult.Entity, 1);
        }

        protected override bool ValidatePayload()
        {
            throw new NotImplementedException();
        }
    }
}
