using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectCreateCommand :
        IDbCommand2<ProjectCreateCommandModel, IdResponseDto>
    { }

    public class ProjectCreateCommand :
        DbCommandBase2<ProjectCreateCommandModel, IdResponseDto>,
        IProjectCreateCommand
    {
        private Project _createEntityRef;

        public ProjectCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Project()
            {
                ClientId = _cmd.ClientId,
                Name = _cmd.Name,
                Description = _cmd.Description,
                Code = _cmd.Code,
                StartDate = _cmd.StartDate,
                EndDate = _cmd.EndDate,
                Status = _cmd.Status,
                ContractModal = _cmd.ContractModal,
                BillingRate = _cmd.BillingRate,
                BillingType = _cmd.BillingType,
                TotalContractValue = _cmd.TotalContractValue,
                ProjectManagerId = _cmd.ProjectManagerId,
                Cost = _cmd.Cost,
                Billing = _cmd.Billing,
                DisplayOrder = _cmd.DisplayOrder,
                Retention = _cmd.Retention,
                Variation = _cmd.Variation,
                ContractValue = _cmd.ContractValue,
            };

            await DbContext.AddAsync(_createEntityRef);

            if (_cmd.ApprovalPath != null)
            {
                var projectTargetEntityType = new List<EntityType>() { EntityType.Procurement, EntityType.Invoice };
                var context = DbContext as AdministrationDbContext;

                var moduleApprovalPaths = projectTargetEntityType.Select(targetEntityType => new EntityModuleApprovalPath()
                {
                    ApprovalPathId = _cmd.ApprovalPath.ApprovalPathId,
                    EntityId = _createEntityRef.Id,
                    EntityType = EntityType.Project,
                    TargetEntityType = targetEntityType,
                });

                await DbContext.AddRangeAsync(moduleApprovalPaths);
            }

            _result.Id = _createEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            var exists = context.Projects.AsNoTracking()
                .Any(p => p.TenantId == UserContext.TenantId &&
                    p.Name == _cmd.Name && p.Code == _cmd.Code);
            if (exists)
            {
                _errorMessages.Add($"Project with name: {_cmd.Name} and code: {_cmd.Code} already exists.");
                return false;
            }

            return true;
        }
    }

    public class ProjectCreateCommandModel
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid? ClientId { get; set; }

        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public int? DisplayOrder { get; set; }

        public decimal? Retention { get; set; } // Original Contract Value

        public decimal? Variation { get; set; }

        public decimal? ContractValue { get; set; } //Adjusted Contract Value

        public ProjectApprovalPathSaveDto ApprovalPath { get; set; }
    }
}
