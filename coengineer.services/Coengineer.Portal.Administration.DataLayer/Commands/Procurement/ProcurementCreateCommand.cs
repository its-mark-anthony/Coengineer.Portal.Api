using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementCreateCommand :
        IDbCommand2<ProcurementCreateCommandModel, Procurement>
    { }

    public class ProcurementCreateCommand :
        DbCommandBase2<ProcurementCreateCommandModel, Procurement>,
        IProcurementCreateCommand
    {
        private readonly IMapper _mapper;

        private Project _project;
        private ICollection<Procurement> _procurements;
        private Procurement _createEntityRef;

        public ProcurementCreateCommand(AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext, dbContext.UserContext)
        { _mapper = mapper; }


        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Procurement()
            {
                OrderNo = GenerateOrderNo(),
                IsApplyGst = _cmd.IsApplyGst,
                OrderDate = _cmd.OrderDate,
                DeliveryDate = _cmd.DeliveryDate,
                Description = _cmd.Description,
                EntityId = _cmd.EntityId,
                EntityType = _cmd.EntityType,
                Delivery = _mapper.Map<Delivery>(_cmd.Delivery),
                Vendor = _mapper.Map<Vendor>(_cmd.Vendor),
                ProcurementItems = CreateLineItems()
            };

            // Update user name for User Id
            if (!Equals(_cmd.Delivery?.ContactUserId, null))
            {
                var context = (DbContext as AdministrationDbContext);
                var userInfo = context.Users
                    .Where(user => user.Id == _cmd.Delivery.ContactUserId)
                    .ToList();
                if (!userInfo.IsNullOrEmpty())
                    _createEntityRef.Delivery.ContactUserName = userInfo.FirstOrDefault()
                        .GenerateDisplayName();
            }

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _project = context.Projects
                .SingleOrDefault(p => p.Id == _cmd.EntityId);

            _procurements = context.Procurements
                .Where(p => p.EntityId == _cmd.EntityId)
                .ToList();

            return _project != null &&
                !_cmd.EntityId.Equals(Guid.Empty);
        }

        private ICollection<ProcurementItem> CreateLineItems()
        {
            if (_cmd.ProcurementItems.IsNullOrEmpty()) { return null; }

            return _cmd.ProcurementItems
                .Select(item => new ProcurementItem()
                {
                    ProcurementId = Guid.Empty,
                    BudgetId = item.BudgetId,
                    Description = item.Description,
                    AccountAllocation = item.AccountAllocation,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Status = DeliveryStatus.Draft,
                }).ToArray();
        }

        private string GenerateOrderNo()
        {
            var context = (DbContext as AdministrationDbContext);
            var maximumCodeGenerated = (!_procurements.IsNullOrEmpty()) ? _procurements
                .Select(procurement =>
                {
                    var splittedCode = procurement.OrderNo?.Split("-");
                    return splittedCode?.Length > 1 ?
                        int.Parse(splittedCode.Last()) :
                        _procurements.Count;
                }).Max() : 0;
            var nextTargetNo = maximumCodeGenerated + 1;
            var sequenceCode = nextTargetNo.ToString("D3");

            var projectCode = !string.IsNullOrWhiteSpace(_project.Code) ?
                    _project.Code :
                    GlobalConstants.DefaultProjectCode;
            return $"{projectCode}-PO-{sequenceCode}";
        }
    }

    public class ProcurementCreateCommandModel
    {
        public bool IsApplyGst { get; set; }
        public Instant OrderDate { get; set; }
        public Instant DeliveryDate { get; set; }
        public string Description { get; set; }
        public Guid EntityId { get; set; }
        public EntityType EntityType { get; set; }
        public DeliveryDto Delivery { get; set; }
        public VendorSaveDto Vendor { get; set; }
        public IEnumerable<ProcurementItemCreateCommandModel> ProcurementItems { get; set; }
    }
}
