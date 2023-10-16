using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ProjectMapping
    {
        public static ProjectDto MapToProjectDto(Project project)
        {
            return project == null ? null : new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Code = project.Code,
                Status = project.Status,
                ClientId = project.ClientId,
                ContractModal = project.ContractModal,
                BillingRate = project.BillingRate,
                BillingType = project.BillingType,
                ProjectManagerId = project.ProjectManagerId,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Cost = project.Cost,
                Billing = project.Billing,
                DisplayOrder = project.DisplayOrder,
                Tasks = ProjectTaskMapping.MapToProjectTaskDtoList(project.Tasks),
                Budgets = ProjectBudgetMapping.MapToProjectBudgetDtoList(project.Budgets),
                TotalContractValue = project.TotalContractValue,
                EntityModuleApprovalPath = EntityModuleApprovalPathMapping.MapToEntityModuleApprovalPathDto(
                            project.EntityModuleApprovalPaths?.FirstOrDefault()),
                TenantId = project.TenantId,
                CompanyId = project.CompanyId,
            };
        }

        public static List<ProjectDto> MapToProjectDtoList(IEnumerable<Project> projects)
        {
            if (projects.IsNullOrEmpty()) { return null; }

            return projects
                .Select(project => MapToProjectDto(project))
                .ToList();
        }

        public static ProjectDetailsDto MapToProjectDetailsDto(
            Project project,
            IEnumerable<Company> companies,
            IEnumerable<ProjectManager> projectManagers,
            TreeBuilderCreator<ProjectBudget, ProjectBudgetDto> budgetBuilder)
        {
            var budgets = new TreeStructureDirector<ProjectBudget, ProjectBudgetDto>(budgetBuilder)
                                .TransformTreeNodes(project.Budgets?.ToList())
                                .ToList();
            return project == null ? null : new ProjectDetailsDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Code = project.Code,
                Status = project.Status,
                ClientId = project.ClientId,
                CompanyName = companies?.FirstOrDefault(
                        entity => entity.Id == project.ClientId)?.Name,
                ContractModal = project.ContractModal,
                BillingRate = project.BillingRate,
                BillingType = project.BillingType,
                ProjectManagerId = project.ProjectManagerId,
                ProjectManagerName = projectManagers?.FirstOrDefault(
                        entity => entity.Id == project.ProjectManagerId)?.UserFullName,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Cost = project.Cost,
                Billing = project.Billing,
                DisplayOrder = project.DisplayOrder,
                TotalContractValue = project.TotalContractValue,
                EstimatedHours = budgets?.Sum(budget => budget.TotalForeCast) ?? 0M,
                ActualHours = budgets?.Sum(budget => budget.TotalActual) ?? 0M,
                Budgets = budgets,
                EntityModuleApprovalPath = EntityModuleApprovalPathMapping.MapToEntityModuleApprovalPathDto(
                            project.EntityModuleApprovalPaths?.FirstOrDefault()),
                Company = CompanyMapping.MapToCompanyDto(companies?.FirstOrDefault(
                            entity => entity.Id == project.ClientId)),
                ProjectManager = ProjectManagerMapping.MapToProjectManagerDetailsDto(projectManagers?.FirstOrDefault(
                            entity => entity.Id == project.ProjectManagerId)),
                TenantId = project.TenantId,
                CompanyId = project.CompanyId,
            };
        }
    }
}
