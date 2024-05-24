using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectUpdateCommand :
        IDbCommand2<ProjectUpdateCommandModel, IdResponseDto>
    {
        Task UpdateApprovalPathAsync(Guid projectId, Guid approvalPathId);
    }

    public class ProjectUpdateCommand(
        AdministrationDbContext dbContext,
        IEntityModuleApprovalPathSaveCommand approvalPathCommand) :
        DbCommandBase2<ProjectUpdateCommandModel, IdResponseDto>(dbContext, dbContext.UserContext),
        IProjectUpdateCommand
    {
        private Project _project;
        private IEntityModuleApprovalPathSaveCommand _approvalPathCommand = approvalPathCommand;

        protected override async Task BuildCommandAsync()
        {
            _project.ClientId = _cmd.ClientId;
            _project.Name = _cmd.Name;
            _project.Description = _cmd.Description;
            _project.Code = _cmd.Code;
            _project.StartDate = _cmd.StartDate;
            _project.EndDate = _cmd.EndDate;
            _project.Status = _cmd.Status;
            _project.ContractModal = _cmd.ContractModal;
            _project.BillingRate = _cmd.BillingRate;
            _project.BillingType = _cmd.BillingType;
            _project.TotalContractValue = _cmd.TotalContractValue;
            _project.ProjectManagerId = _cmd.ProjectManagerId;
            _project.Cost = _cmd.Cost;
            _project.Retention = _cmd.Retention;
            _project.Variation = _cmd.Variation;
            _project.ContractValue = _cmd.ContractValue;
            _project.Abn = _cmd.Abn;
            _project.TradingAs = _cmd.TradingAs;
            _project.PrincipalEngineerId = _cmd.PrincipalEngineerId;
            _project.TsApprovalPathId = _cmd.TsApprovalPathId;
            _project.InvoiceThreshold = _cmd.InvoiceThreshold;
            _project.ProcurementThreshold = _cmd.ProcurementThreshold;

            // Recreate the project contacts
            _project.ProjectContacts = ApplyProjectContact(_project.ProjectContacts?.ToList());

            DbContext.UpdateRange(_project);
            _result.Id = _project.Id;

            // Update the associated approval path for the projects
            if (_cmd.ApprovalPath != null)
            {
                await UpdateApprovalPathAsync(_project.Id, _cmd.ApprovalPath.ApprovalPathId);
            }
        }

        public async Task UpdateApprovalPathAsync(Guid projectId, Guid approvalPathId)
        {
            var targetEntityTypes = new List<EntityType>() { EntityType.Procurement, EntityType.Invoice };
            foreach (var targetEntityType in targetEntityTypes)
            {
                await _approvalPathCommand.ExecuteAsync(new EntityModuleApprovalPathSaveCommandModel()
                {
                    EntityId = projectId,
                    EntityType = EntityType.Project,
                    ApprovalPathId = approvalPathId,
                    TargetEntityType = targetEntityType
                });
            }
        }

        public List<ProjectContact> ApplyProjectContact(List<ProjectContact> projectContacts)
        {
            projectContacts ??= new List<ProjectContact>();
            foreach (var contact in projectContacts)
            {
                if (_cmd.ProjectContact != null && contact.Category == ProjectContactCategory.Main)
                {
                    contact.Name = _cmd.ProjectContact.Name;
                    contact.Title = _cmd.ProjectContact.Title;
                    contact.Email = _cmd.ProjectContact.Email;
                    contact.PhoneNumber1 = _cmd.ProjectContact.PhoneNumber1;
                    contact.PhoneNumber2 = _cmd.ProjectContact.PhoneNumber2;
                }
                else if (_cmd.AccountContact != null && contact.Category == ProjectContactCategory.Account)
                {
                    contact.Name = _cmd.AccountContact.Name;
                    contact.Title = _cmd.AccountContact.Title;
                    contact.Email = _cmd.AccountContact.Email;
                    contact.PhoneNumber1 = _cmd.AccountContact.PhoneNumber1;
                    contact.PhoneNumber2 = _cmd.AccountContact.PhoneNumber2;
                }
            }

            if (_cmd.ProjectContact != null &&
                !projectContacts.Any(c => c.Category == ProjectContactCategory.Main))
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
            if (_cmd.AccountContact != null &&
                !projectContacts.Any(c => c.Category == ProjectContactCategory.Account))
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
            return projectContacts;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _project = context.Projects
                .Include(p => p.ProjectContacts)
                .SingleOrDefault(project => project.Id == _cmd.ProjectId);

            var exists = context.Projects.AsNoTracking()
                .Any(p => p.TenantId == UserContext.TenantId &&
                    p.Id != _cmd.ProjectId &&
                    p.Name == _cmd.Name &&
                    p.Code == _cmd.Code);
            if (exists)
            {
                _errorMessages.Add($"Project with name: {_cmd.Name} and code: {_cmd.Code} already exists.");
                return false;
            }


            return _project != null &&
                !_cmd.ProjectId.Equals(Guid.Empty);
        }
    }

    public class ProjectUpdateCommandModel
    {
        public Guid ProjectId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid ClientId { get; set; }

        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; } // Original Contract Value

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Retention { get; set; }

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
