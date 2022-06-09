using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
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
                ProcurementLineItems = CreateLineItems()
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

            _procurements = context.Procurements
                .Where(p => p.EntityId == _cmd.EntityId)
                .ToList();

            if (_cmd.EntityType == EntityType.Project)
            {
                // Check Approval Path of Project
                var _project = context.Projects
                        .Include(project => project.EntityModuleApprovalPaths)
                            .ThenInclude(path => path.Module)
                        .SingleOrDefault(project => project.Id == _cmd.EntityId);

                if (_project == null)
                {
                    _errorMessages.Add($"Error assigned entity {_cmd.EntityId} is not found.");
                    return false;
                }

                if (!_project.EntityModuleApprovalPaths.Any(path => path.Module.Code == EntityType.Procurement))
                {
                    var name = EntityType.GetName(_cmd.EntityType);
                    _errorMessages.Add($"Error no approval path assigned on {name}");
                    return false;
                }
            }

            return !_cmd.EntityId.Equals(Guid.Empty);
        }

        private ICollection<ProcurementLineItem> CreateLineItems()
        {
            if (_cmd.ProcurementLineItems.IsNullOrEmpty()) { return null; }

            return _cmd.ProcurementLineItems
                .Select(item => new ProcurementLineItem()
                {
                    ProcurementId = Guid.Empty,
                    ItemId = item.ItemId,
                    ItemType = item.ItemType,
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

            return CommonUtility.FormatOrderNo(GlobalConstants.ProcurementPO, sequenceCode);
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
        public DeliverySaveDto Delivery { get; set; }
        public VendorSaveDto Vendor { get; set; }
        public IEnumerable<ProcurementLineItemCreateCommandModel> ProcurementLineItems { get; set; }
    }
}
