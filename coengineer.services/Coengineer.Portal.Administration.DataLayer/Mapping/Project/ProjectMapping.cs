using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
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
                PrincipalEngineerId = project.PrincipalEngineerId,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Cost = project.Cost,
                Billing = project.Billing,
                DisplayOrder = project.DisplayOrder,
                Tasks = ProjectTaskMapping.MapToProjectTaskDtoList(project.Tasks),
                Budgets = ProjectBudgetMapping.MapToProjectBudgetDtoList(project.Budgets),
                TotalContractValue = project.TotalContractValue,
                Retention = project.Retention,
                Variation = project.Variation,
                ContractValue = project.ContractValue,
                PoApprovalPathId = project.EntityModuleApprovalPaths?.FirstOrDefault()?.ApprovalPathId,
                TsApprovalPathId = project.TsApprovalPathId,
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
            IEnumerable<Client> clients,
            IEnumerable<User> users,
            TreeBuilderCreator<ProjectBudget, ProjectBudgetDto> budgetBuilder,
            IEnumerable<Guid> projectUserFavorites,
            IEnumerable<ApprovalPath> approvalPaths,
            IEnumerable<ProjectClientEngagementPurchaseOrder> pOClientEngagements,
            IEnumerable<ProjectResource> projectResources)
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
                ClientName = clients?.FirstOrDefault(
                        entity => entity.Id == project.ClientId)?.Name,
                ContractModal = project.ContractModal,
                BillingRate = project.BillingRate,
                BillingType = project.BillingType,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Cost = project.Cost,
                Billing = project.Billing,
                DisplayOrder = project.DisplayOrder,
                IsStarred = !projectUserFavorites.IsNullOrEmpty() ? projectUserFavorites.Contains(project.Id) : false,
                TotalContractValue = project.TotalContractValue,
                EstimatedHours = budgets?.Sum(budget => budget.TotalForeCast) ?? 0M,
                ActualHours = budgets?.Sum(budget => budget.TotalActual) ?? 0M,
                Retention = project.Retention,
                Variation = project.Variation,
                ContractValue = pOClientEngagements?.Where(engagement => 
                    engagement.ClientEngagement.ProjectId.Equals(project.Id)).Sum(engagement => engagement.OrderValue),
                Budgets = budgets,
                PoApprovalPathId = project.EntityModuleApprovalPaths?.FirstOrDefault()?.ApprovalPathId,
                PoApprovalPath = ApprovalPathMapping
                    .MapToApprovalPathDetailsDto(project.EntityModuleApprovalPaths?.FirstOrDefault()?.ApprovalPath),
                Client = ClientMapping.MapToClientDto(clients?.FirstOrDefault(
                            entity => entity.Id == project.ClientId)),
                ProjectManagerId = project.ProjectManagerId,
                ProjectManager = UserMapping.MapToUserDto(users?.FirstOrDefault(
                            uesr => uesr.Id == project.ProjectManagerId)),
                Abn = project.Abn,
                TradingAs = project.TradingAs,
                PrincipalEngineerId = project.PrincipalEngineerId,
                PrincipalEngineer = UserMapping.MapToUserDto(users?.FirstOrDefault(
                            uesr => uesr.Id == project.PrincipalEngineerId)),
                TsApprovalPathId = project.TsApprovalPathId,
                TsModuleApprovalPath = ApprovalPathMapping.MapToApprovalPathDetailsDto(approvalPaths?.FirstOrDefault(
                            entity => entity.Id == project.TsApprovalPathId)),
                ProjectContact = MapToProjectContactDto(project.ProjectContacts?.FirstOrDefault(
                            entity => entity.Category == ProjectContactCategory.Main)),
                AccountContact = MapToProjectContactDto(project.ProjectContacts?.FirstOrDefault(
                            entity => entity.Category == ProjectContactCategory.Account)),
                InvoiceThreshold = project.InvoiceThreshold,
                ProcurementThreshold = project.ProcurementThreshold,
                TenantId = project.TenantId,
                CompanyId = project.CompanyId,
                ProjectResources = projectResources.Where(r => r.ProjectId == project.Id).Select(MapToProjectResourceDto).ToList(),
            };
        }

        public static ProjectContactDto MapToProjectContactDto(ProjectContact projectContact)
        {
            return projectContact == null ? null : new ProjectContactDto
            {
                Id = projectContact.Id,
                Name = projectContact.Name,
                Title = projectContact.Title,
                Email = projectContact.Email,
                PhoneNumber1 = projectContact.PhoneNumber1,
                PhoneNumber2 = projectContact.PhoneNumber2,
            };
        }

        public static List<ProjectResourceDto> MapToProjectResourceDto(IEnumerable<ProjectResource> projectResources)
        {
            if (projectResources.IsNullOrEmpty()) return null;

            return projectResources
                .Select(MapToProjectResourceDto)
                .ToList();
        }

        public static ProjectResourceDto MapToProjectResourceDto(ProjectResource projectResource)
        {
            return projectResource == null ? null : new ProjectResourceDto
            {
                Id = projectResource.Id,
                UserId = projectResource.UserId,
            };
        }
    }
}
