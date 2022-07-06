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
    public interface IProjectUpdateCommand :
        IDbCommand2<ProjectUpdateCommandModel, IdResponseDto>
    { }

    public class ProjectUpdateCommand :
        DbCommandBase2<ProjectUpdateCommandModel, IdResponseDto>,
        IProjectUpdateCommand
    {
        private Project _project;
        private List<EntityModuleApprovalPath> _entityModuleApprovalPaths;

        public ProjectUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _project.CompanyId = _cmd.CompanyId;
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

            SetEntityModuleApprovalPath();

            await Task.Run(() => {
                DbContext.UpdateRange(_project);
                DbContext.UpdateRange(_entityModuleApprovalPaths);
            });
            _result.Id = _project.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _project = context.Projects
                .SingleOrDefault(project => project.Id == _cmd.ProjectId);

            if (_cmd.EntityModuleApprovalPath != null)
            {
                _entityModuleApprovalPaths = context.EntityModuleApprovalPaths
                .Where(path => path.EntityId == _cmd.EntityModuleApprovalPath.EntityId)
                .AsNoTracking()
                .ToList();
            }

            return _project != null &&
                !_cmd.ProjectId.Equals(Guid.Empty);
        }

        private void SetEntityModuleApprovalPath()
        {
            var projectModuleCode = new List<EntityType>() { EntityType.Procurement, EntityType.Invoice };
            var context = DbContext as AdministrationDbContext;
            var moduleCodes = context.Modules
                .Where(module => projectModuleCode.Contains(module.Code))
                .AsNoTracking()
                .AsEnumerable();

            // Update Approval Path Id
            foreach (var path in _entityModuleApprovalPaths)
                path.ApprovalPathId = _cmd.EntityModuleApprovalPath.ApprovalPathId;

            // Apply missing Entity Approval Path
            var newModulePath = moduleCodes
                .Where(module => !_entityModuleApprovalPaths.Any(path => path.ModuleId == module.Id))
                .Select(module => new EntityModuleApprovalPath()
                {
                    ApprovalPathId = _cmd.EntityModuleApprovalPath.ApprovalPathId,
                    EntityId = _cmd.ProjectId,
                    EntityType = EntityType.Project,
                    ModuleId = module.Id
                });
            _entityModuleApprovalPaths = newModulePath.Concat(_entityModuleApprovalPaths).ToList();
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

        public Guid? CompanyId { get; set; }

        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; }

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public ProjectApprovalPathSaveDto EntityModuleApprovalPath { get; set; }
    }
}
