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
    public interface IProjectCloneCommand : 
        IDbCommand2<ProjectCloneCommandModel, IdResponseDto> { }

    public class ProjectCloneCommand : 
        DbCommandBase2<ProjectCloneCommandModel, IdResponseDto>,
        IProjectCloneCommand
    {
        private readonly IMapper _mapper;

        private Project _copyEntity;
        private IEnumerable<EntityModuleApprovalPath> _copyApprovalPaths;
        private Project _cloneEntityRef;

        public ProjectCloneCommand(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext, dbContext.UserContext)
        { _mapper = mapper; }

        protected override async Task BuildCommandAsync()
        {
            _cloneEntityRef = _mapper.Map<Project>(_copyEntity);
            _cloneEntityRef.Id = Guid.Empty;
            _cloneEntityRef.Name = _cmd.Name;
            _cloneEntityRef.Code = _cmd.Code;
            _cloneEntityRef.Description = _cmd.Description;
            _cloneEntityRef.StartDate = _cmd.StartDate;
            _cloneEntityRef.EndDate = _cmd.EndDate;
            _cloneEntityRef.Status = _cmd.Status;
            _cloneEntityRef.ContractModal = _cmd.ContractModal;
            _cloneEntityRef.ClientId = _cmd.ClientId;
            _cloneEntityRef.BillingRate = _cmd.BillingRate;

            await DbContext.AddAsync(_cloneEntityRef);

            if (!_copyApprovalPaths.IsNullOrEmpty())
            {
                var _cloneApprovalPaths = new List<EntityModuleApprovalPath>();
                _cloneApprovalPaths.ForEach(path =>
                {
                    _cloneApprovalPaths.Add(new EntityModuleApprovalPath()
                    {
                        EntityId = _cloneEntityRef.Id,
                        EntityType = EntityType.Project,
                        TargetEntityType = path.TargetEntityType,
                        ApprovalPathId = path.ApprovalPathId
                    });
                });
                await DbContext.AddRangeAsync(_cloneApprovalPaths);
            }
            _result.Id = _cloneEntityRef.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);

            _copyEntity = context.Projects
                .AsNoTracking()
                .SingleOrDefault(p => p.Id == _cmd.ProjectId);

            _copyApprovalPaths = context.EntityModuleApprovalPaths
                .AsNoTracking()
                .Where(path => path.EntityId == _cmd.ProjectId)
                .AsEnumerable();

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

            return _copyEntity != null &&
                !_cmd.ProjectId.Equals(Guid.Empty);
        }
    }

    public class ProjectCloneCommandModel
    {
        public Guid ProjectId { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public ContractModal ContractModal { get; set; }

        public Guid? ClientId { get; set; }

        public BillingRate? BillingRate { get; set; }
    }
}
