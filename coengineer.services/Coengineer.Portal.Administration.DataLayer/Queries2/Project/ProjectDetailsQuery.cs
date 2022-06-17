using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectDetailsQuery :
        IDbQuery2<ProjectDetailsDto, ProjectDetailCriteria>
    { }

    public class ProjectDetailsQuery :
        DbQueryBase2<ProjectDetailsDto, ProjectDetailCriteria>,
        IProjectDetailsQuery
    {
        private readonly IMapper _mapper;

        public ProjectDetailsQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<ProjectDetailsDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var projectManagers = context.ProjectManagers
                .Include(managers => managers.User)
                .AsEnumerable();

            var companies = context.Companies
                .AsEnumerable();

            var query = context.Projects
                .Include(project => project.Tasks)
                    .ThenInclude(task => task.TimesheetEntries)
                .Include(project => project.EntityModuleApprovalPaths)
                    .ThenInclude(path => path.Module)
                .Include(project => project.EntityModuleApprovalPaths)
                    .ThenInclude(path => path.ApprovalPath)
                .Where(project => project.Id.Equals(_criteria.ProjectId));

            // Create the tree structure of the tasks obtained
            var treeBuilder = new TreeBuilderCreator<ProjectTask, ProjectTaskDto>(
                task => _mapper.Map<ProjectTaskDto>(task),
                task => !task.ParentTaskId.HasValue,
                (parent, target) => parent.Id == target.ParentTaskId,
                (parent, child) => parent.Tasks.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            return query.Select(project => new ProjectDetailsDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Code = project.Code,
                Status = project.Status,
                CompanyId = project.CompanyId,
                CompanyName = companies.FirstOrDefault(
                    entity => entity.Id == project.CompanyId).Name,
                ContractModal = project.ContractModal,
                BillingRate = project.BillingRate,
                BillingType = project.BillingType,
                ProjectManagerId = project.ProjectManagerId,
                ProjectManagerName = projectManagers.FirstOrDefault(
                    entity => entity.Id == project.ProjectManagerId).UserFullName,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Cost = project.Cost,
                Billing = project.Billing,
                DisplayOrder = project.DisplayOrder,
                TotalContractValue = project.TotalContractValue,
                Tasks = new TreeStructureDirector<ProjectTask, ProjectTaskDto>(treeBuilder)
                        .TransformTreeNodes(project.Tasks.ToList())
                        .ToList(),
                EntityModuleApprovalPath = _mapper.Map<EntityModuleApprovalPathDto>(
                    project.EntityModuleApprovalPaths.FirstOrDefault()),
                Company = _mapper.Map<CompanyDto>(companies.FirstOrDefault(
                    entity => entity.Id == project.CompanyId)),
                ProjectManager = _mapper.Map<ProjectManagerDetailsDto>(projectManagers.FirstOrDefault(
                    entity => entity.Id == project.ProjectManagerId)),
            });
        }
    }

    public class ProjectDetailCriteria
    {
        public Guid ProjectId { get; set; }
    }
}
