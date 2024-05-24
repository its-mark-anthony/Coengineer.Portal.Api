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

    public class ProjectCreateCommand(AdministrationDbContext dbContext) :
        DbCommandBase2<ProjectCreateCommandModel, IdResponseDto>(dbContext, dbContext.UserContext),
        IProjectCreateCommand
    {
        private Project _createEntityRef;

        protected override async Task BuildCommandAsync()
        {
            // Project Contacts
            var projectContacts = new List<ProjectContact>();
            if (_cmd.ProjectContact != null)
            {
                projectContacts.Add(new ProjectContact()
                {
                    Name = _cmd.ProjectContact.Name,
                    Title = _cmd.ProjectContact.Title,
                    Email = _cmd.ProjectContact.Email,
                    PhoneNumber1 = _cmd.ProjectContact.PhoneNumber1,
                    PhoneNumber2 = _cmd.ProjectContact.PhoneNumber2,
                    Category = ProjectContactCategory.Main,
                });
            }
            if (_cmd.AccountContact != null)
            {
                projectContacts.Add(new ProjectContact()
                {
                    Name = _cmd.AccountContact.Name,
                    Title = _cmd.AccountContact.Title,
                    Email = _cmd.AccountContact.Email,
                    PhoneNumber1 = _cmd.AccountContact.PhoneNumber1,
                    PhoneNumber2 = _cmd.AccountContact.PhoneNumber2,
                    Category = ProjectContactCategory.Account,
                });
            }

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
                Abn = _cmd.Abn,
                TradingAs = _cmd.TradingAs,
                PrincipalEngineerId = _cmd.PrincipalEngineerId,
                TsApprovalPathId = _cmd.TsApprovalPathId,
                InvoiceThreshold = _cmd.InvoiceThreshold,
                ProcurementThreshold = _cmd.ProcurementThreshold,
                ProjectContacts = projectContacts.IsNullOrEmpty() ? null : projectContacts,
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

        public string Abn { get; set; }

        public string TradingAs { get; set; }

        public Guid? PrincipalEngineerId { get; set; }

        public Guid? TsApprovalPathId { get; set; }

        public decimal InvoiceThreshold { get; set; }

        public decimal ProcurementThreshold { get; set; }

        public ProjectContactSaveDto ProjectContact { get; set; }
        public ProjectContactSaveDto AccountContact { get; set; }
    }
}
