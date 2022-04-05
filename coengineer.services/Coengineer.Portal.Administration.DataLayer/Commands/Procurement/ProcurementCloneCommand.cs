using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementCloneCommand : 
        IDbCommand2<ProcurementCloneCommandModel, Procurement> { }

    public class ProcurementCloneCommand : 
        DbCommandBase2<ProcurementCloneCommandModel, Procurement>,
        IProcurementCloneCommand
    {
        private readonly IMapper _mapper;

        private Procurement _copyEntity;
        private Procurement _cloneEntityRef;

        public ProcurementCloneCommand(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext, dbContext.UserContext)
        { _mapper = mapper; }

        protected override async Task BuildCommandAsync()
        {
            _cloneEntityRef = _mapper.Map<Procurement>(_copyEntity);

            _cloneEntityRef.Id = Guid.Empty;
            _cloneEntityRef.OrderNo = GenerateOrderNo();
            _cloneEntityRef.Delivery.Id = Guid.Empty;
            _cloneEntityRef.Delivery.EntityId = Guid.Empty;
            _cloneEntityRef.Vendor.Id = Guid.Empty;
            _cloneEntityRef.Vendor.EntityId = Guid.Empty;

            foreach (var lineItem in _cloneEntityRef.ProcurementItems)
            {
                lineItem.Id = Guid.Empty;
                lineItem.ProcurementId = Guid.Empty;
            }

            await DbContext.AddAsync(_cloneEntityRef);
            _result = _cloneEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _copyEntity = context.Procurements
                .Include(entity => entity.Delivery)
                .Include(entity => entity.Vendor)
                .Include(entity => entity.ProcurementItems)
                .SingleOrDefault(p => p.Id == _cmd.Id);

            return _copyEntity != null &&
                !_cmd.Id.Equals(Guid.Empty);
        }

        private string GenerateOrderNo()
        {
            var context = (DbContext as AdministrationDbContext);
            var project = context.Projects
                .SingleOrDefault(entity => entity.Id.Equals(_copyEntity.EntityId));

            var procurements = context.Procurements
                .Where(entity => entity.EntityId.Equals(_copyEntity.EntityId))
                .ToList();

            int maximumCodeGenerated = (!procurements.IsNullOrEmpty()) ? procurements
                .Select(procurement =>
                {
                    var count = procurements.Count();
                    var splittedCode = procurement.OrderNo?.Split("-");

                    if (splittedCode?.Length > 1 &&
                        int.TryParse(splittedCode.Last(), out var code))
                        count = code;

                    return count;
                }).Max() : 0;
            var nextTargetNo = maximumCodeGenerated + 1;
            var sequenceCode = nextTargetNo.ToString("D3");

            var projectCode = !string.IsNullOrWhiteSpace(project.Code) ?
                    project.Code :
                    GlobalConstants.DefaultProjectCode;
            return $"{projectCode}-PO-{sequenceCode}";
        }
    }

    public class ProcurementCloneCommandModel
    {
        public Guid Id { get; set; }
    }
}
