using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementQuery :
        IDbQuery2<ProcurementDto, BaseCriteria>
    { }

    public class ProcurementQuery :
        DbQueryBase2<ProcurementDto, BaseCriteria>,
        IProcurementQuery
    {
        private readonly IMapper _mapper;

        public ProcurementQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<ProcurementDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Procurements
                .Include(procurement => procurement.Delivery)
                .Include(procurement => procurement.Vendor)
                    .ThenInclude(vendor => vendor.Attachments)
                .Include(procurement => procurement.ProcurementLineItems)
                .Include(procurement => procurement.EntityModuleApprovalPaths)
                    .ThenInclude(path => path.Module)
                .Include(timesheet => timesheet.ApprovalHistories)
                    .ThenInclude(history => history.Approver)
                        .ThenInclude(approver => approver.User)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    procurement => procurement.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    procurement => _criteria.Ids.Contains(procurement.Id));

            var taxPercent = GetTaxPercentage();
            return query.Select(entity => new ProcurementDto
            {
                Id = entity.Id,
                OrderNo = entity.OrderNo,
                IsApplyGst = entity.IsApplyGst,
                OrderDate = entity.OrderDate,
                DeliveryDate = entity.DeliveryDate,
                Description = entity.Description,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                Delivery = _mapper.Map<DeliveryDto>(entity.Delivery),
                Vendor = _mapper.Map<VendorDto>(entity.Vendor),
                TaxPercent = taxPercent,
                ProcurementLineItems = _mapper.Map<List<ProcurementLineItemDto>>(entity.ProcurementLineItems),
                HasApprovalPath = entity.EntityModuleApprovalPaths.Any(
                    path => path.Module.Code == EntityType.Procurement),

                //TODO When Approval Processor is upgraded to new query apply it here
                //Status = entity.Status,
                //ApprovalProcessor = entity.ApprovalHistories
            });
        }

        private decimal GetTaxPercentage()
        {
            decimal taxValue = 0M;
            string taxPercentage = string.Empty;
            var context = (DbContext as AdministrationDbContext);
            var coreSettingsCategories = context.CoreSettingCategories
                .Include(categories => categories.CoreSettings)
                .Where(categories => categories.EntityType == EntityType.Company)
                .AsEnumerable();
            if (coreSettingsCategories == null) { return taxValue; }

            CoreSetting coreSetting = null;
            foreach (var category in coreSettingsCategories)
            {
                coreSetting = category.CoreSettings.SingleOrDefault(coreSetting =>
                    coreSetting.Code.Equals(SettingConstants.CompanyProcurementDefaultTaxPercentage));
                if (coreSetting != null)
                    break;
            }

            taxPercentage = context.UserSettings
                    .SingleOrDefault(settings => settings.UserId == UserContext.UserId &&
                        settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            if (string.IsNullOrWhiteSpace(taxPercentage))
                taxPercentage = context.CompanySettings
                        .SingleOrDefault(settings => settings.CompanyId == UserContext.CompanyId &&
                            settings.CoreSettingId.Equals(coreSetting.Id))?.Value;

            decimal.TryParse(taxPercentage, out taxValue);
            return taxValue;
        }
    }
}
