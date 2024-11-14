using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AutoMapper;

using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Caching;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class LookupService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<LookupService> logger,
        ICacheOperation cacheOperation,
        IApprovalPathListQuery approvalPathQuery,
        IClientQuery clientQuery,
        IProjectClientContractListQuery contractQuery,
        IDepartmentListQuery departmentQuery,
        IPositionListQuery positionQuery,
        IProjectBudgetListQuery projectBudgetQuery,
        IProjectListQuery projectQuery,
        IProjectTaskListQuery projectTaskQuery,
        IProjectClientPurchaseOrderListQuery purchaseOrderQuery,
        IUserListQuery userQuery,
        IContactListQuery contactQuery,
        IVendorQuery vendorQuery,
        ICurrencyQuery currencyQuery,
        IProjectUserFavoriteQuery projectUserFavoriteQuery,
        IDeliveryQuery deliveryQuery)
        : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), ILookupService
    {
        private readonly ICacheOperation cacheOperation = cacheOperation;

        private readonly IApprovalPathListQuery approvalPathQuery = approvalPathQuery;
        private readonly IClientQuery clientQuery = clientQuery;
        private readonly IProjectClientContractListQuery contractQuery = contractQuery;
        private readonly IDepartmentListQuery departmentQuery = departmentQuery;
        private readonly IPositionListQuery positionQuery = positionQuery;
        private readonly IProjectBudgetListQuery projectBudgetQuery = projectBudgetQuery;
        private readonly IProjectListQuery projectQuery = projectQuery;
        private readonly IProjectTaskListQuery projectTaskQuery = projectTaskQuery;
        private readonly IProjectClientPurchaseOrderListQuery purchaseOrderQuery = purchaseOrderQuery;
        private readonly IUserListQuery userQuery = userQuery;
        private readonly IContactListQuery contactQuery = contactQuery;
        private readonly IVendorQuery vendorQuery = vendorQuery;
        private readonly ICurrencyQuery currencyQuery = currencyQuery;
        private readonly IProjectUserFavoriteQuery projectUserFavoriteQuery = projectUserFavoriteQuery;
        private readonly IDeliveryQuery deliveryQuery = deliveryQuery;

        public async Task<Response<List<ApprovalPathDto>>> GetApprovalPathsAsync()
        {
            try
            {
                var approvalPaths = await approvalPathQuery
                    .GetQuery(new ApprovalPathListCriteria())
                    .Cast<ApprovalPathDto>()
                    .ToListAsync();
                var totalCount = approvalPathQuery.GetTotalCount();

                return Response<List<ApprovalPathDto>>.Success(approvalPaths, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ApprovalPathDto>>.BadRequestError(
                    $"Error while retrieving approval paths.");
            }
        }

        public async Task<Response<List<ClientDto>>> GetClientsAsync()
        {
            try
            {
                var companies = await clientQuery
                    .GetQuery(new())
                    .ToListAsync();
                var totalCount = clientQuery.GetTotalCount();

                return Response<List<ClientDto>>.Success(companies, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ClientDto>>.BadRequestError(
                    $"Error while retrieving clients.");
            }
        }

        public async Task<Response<List<ProjectClientContractDto>>> GetContractsAsync(Guid projectId)
        {
            try
            {
                var contracts = await contractQuery
                    .GetQuery(new ProjectClientContractListCriteria() { ProjectId = projectId })
                    .ToListAsync();
                var totalCount = contractQuery.GetTotalCount();

                return Response<List<ProjectClientContractDto>>.Success(contracts, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectClientContractDto>>.BadRequestError(
                    $"Error while retrieving client engagement contracts.");
            }
        }

        public async Task<Response<List<DepartmentDto>>> GetDepartmentAsync()
        {
            try
            {
                var departments = await departmentQuery
                    .GetQuery(new DepartmentListCriteria())
                    .ToListAsync();
                var totalCount = departmentQuery.GetTotalCount();

                return Response<List<DepartmentDto>>.Success(departments, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DepartmentDto>>.BadRequestError(
                    $"Error while retrieving departments.");
            }
        }

        public async Task<Response<List<PositionDto>>> GetPositionsAsync()
        {
            try
            {
                var positions = await positionQuery
                    .GetQuery(new PositionListCriteria())
                    .ToListAsync();
                var totalCount = positionQuery.GetTotalCount();

                return Response<List<PositionDto>>.Success(positions, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<PositionDto>>.BadRequestError(
                    $"Error while retrieving positions.");
            }
        }

        public async Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetsAsync(Guid projectId)
        {
            try
            {
                var budgets = await projectBudgetQuery
                    .GetQuery(new() { ProjectId = projectId, IncludeComputation = false})
                    .ToListAsync();
                var totalCount = projectBudgetQuery.GetTotalCount();

                // Create the tree structure of the budgets obtained
                var treeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetDto>(
                    budget => ProjectBudgetMapping.MapToProjectBudgetDto(budget),
                    budget => !budget.ParentBudgetId.HasValue,
                    (parent, target) => parent.Id == target.ParentBudgetId,
                    (parent, child) => parent.Budgets.Add(child),
                    (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

                var budgetsTree = new TreeStructureDirector<ProjectBudget, ProjectBudgetDto>(treeBuilder)
                    .TransformTreeNodes(budgets)
                    .ToList();

                return Response<List<ProjectBudgetDto>>.Success(budgetsTree, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectBudgetDto>>.BadRequestError(
                    $"Error while retrieving budgets.");
            }
        }

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync()
        {
            try
            {
                var projects = await cacheOperation.GetAsync<List<ProjectDto>>(CacheConstants.ProjectList);
                if (projects.IsNullOrEmpty())
                {
                    projects = projectQuery.GetQuery(new ProjectListCriteria()
                    {
                        ShowNotClosedProject = true,
                        ShowAllProjects = true,
                        ShowAllByTenant = true,
                    }).Cast<ProjectDto>().ToList();
                    await cacheOperation.StoreAsync(CacheConstants.ProjectList, projects);
                }

                // Check if user don't have access on all project
                if (!UserContext.HasAccessOnAllProjects())
                {
                    projects = projects
                    .Where(p => p.CompanyId == UserContext.CompanyId)
                    .ToList();
                }

                var projectUserFavorite = await projectUserFavoriteQuery
                    .GetQuery(new ProjectUserFavoriteQueryFilter { UserId = UserContext.UserId })
                    .ToListAsync();

                // Sort by logged in user favorite list
                if (!projectUserFavorite.IsNullOrEmpty())
                {
                    projects = projects
                        .OrderBy(entity => projectUserFavorite
                            .Any(favorite => favorite.ProjectId == entity.Id) ? false : true)
                        .ToList();
                }

                return Response<List<ProjectDto>>.Success(projects, projects.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectDto>>.BadRequestError(
                    $"Error while retrieving projects.");
            }
        }

        public async Task<Response<List<ProjectClientPurchaseOrderDto>>> GetPurchaseOrdersAsync(Guid projectId)
        {
            try
            {
                var purchaseOrders = await purchaseOrderQuery
                    .GetQuery(new ProjectClientPurchaseOrderListCriteria() { ProjectId = projectId })
                    .ToListAsync();

                var totalCount = purchaseOrderQuery.GetTotalCount();
                return Response<List<ProjectClientPurchaseOrderDto>>.Success(purchaseOrders, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectClientPurchaseOrderDto>>.BadRequestError(
                    $"Error while retrieving project client engagement purchase orders.");
            }
        }

        public async Task<Response<List<ProjectTaskDto>>> GetProjectTasksAsync(Guid projectId)
        {
            try
            {
                var tasks = await projectTaskQuery
                    .GetQuery(new ProjectTaskListCriteria() { ProjectId = projectId })
                    .ToListAsync();

                // Create the tree structure of the tasks obtained
                var treeBuilder = new TreeBuilderCreator<ProjectTask, ProjectTaskDto>(
                    task => ProjectTaskMapping.MapToProjectTaskDto(task),
                    task => !task.ParentTaskId.HasValue,
                    (parent, target) => parent.Id == target.ParentTaskId,
                    (parent, child) => parent.Tasks.Add(child),
                    (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

                var tasksTree = new TreeStructureDirector<ProjectTask, ProjectTaskDto>(treeBuilder)
                    .TransformTreeNodes(tasks)
                    .ToList();

                var totalCount = projectTaskQuery.GetTotalCount();
                return Response<List<ProjectTaskDto>>.Success(tasksTree, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectTaskDto>>.BadRequestError(
                    $"Error while retrieving budgets.");
            }
        }

        public async Task<Response<List<UserDto>>> GetUsersAsync()
        {
            try
            {
                var userList = await userQuery
                    .GetQuery(new UserListCriteria() { IsActive = new List<bool> { true } })
                    .ToListAsync();
                var totalCount = userQuery.GetTotalCount();

                userList = userList.OrderBy(user => user.FullName).ToList();
                return Response<List<UserDto>>.Success(userList, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<UserDto>>.BadRequestError(
                    $"Error while retrieving users.");
            }
        }

        public async Task<Response<List<ContactDto>>> GetContactsAsync(ContactCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ContactListCriteria>(criteria);
                var contactList = await contactQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = contactQuery.GetTotalCount();

                return Response<List<ContactDto>>.Success(contactList, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ContactDto>>.BadRequestError(
                    $"Error while retrieving contacts.");
            }
        }

        public async Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<VendorQueryCriteria>(criteria);
                var vendors = await vendorQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();

                vendors = vendors
                    .DistinctBy(v => new { v.Name })
                    .OrderBy(v => v.Name)
                    .ToList();

                return Response<List<VendorDto>>.Success(vendors, vendors.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<VendorDto>>.BadRequestError(
                    $"Error while retrieving vendors.");
            }
        }

        public async Task<Response<List<ProjectDto>>> GetCompanyProjectsAsync(Guid companyId)
        {
            try
            {
                var projects = await cacheOperation.GetAsync<List<ProjectDto>>(CacheConstants.ProjectList);
                if (projects.IsNullOrEmpty())
                {
                    projects = [.. projectQuery.GetQuery(new ProjectListCriteria()
                    {
                        ShowNotClosedProject = true,
                        ShowAllProjects = true,
                        ShowAllByTenant = true,
                    }).Cast<ProjectDto>()];
                    await cacheOperation.StoreAsync(CacheConstants.ProjectList, projects);
                }

                if (!UserContext.HasAccessOnAllProjects())
                { 
                    projects = projects.Where(p => !p.ProjectResources.IsNullOrEmpty())
                        .Where(p => p.ProjectResources.Any(r => r.UserId == UserContext.UserId))
                        .ToList();
                }

                projects = projects
                    .Where(p => p.CompanyId == companyId)
                    .ToList();

                var projectUserFavorite = await projectUserFavoriteQuery
                    .GetQuery(new ProjectUserFavoriteQueryFilter { UserId = UserContext.UserId })
                    .ToListAsync();

                // Sort by logged in user favorite list
                if (!projectUserFavorite.IsNullOrEmpty())
                {
                    projects = [.. projects
                        .OrderBy(entity => !projectUserFavorite
                            .Any(favorite => favorite.ProjectId == entity.Id))];
                }

                return Response<List<ProjectDto>>.Success(projects, projects.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectDto>>.BadRequestError(
                    $"Error while retrieving projects.");
            }
        }

        public async Task<Response<List<CurrencyDto>>> GetCurrenciesAsync()
        {
            try
            {
                var currencies = await cacheOperation.GetAsync<List<CurrencyDto>>(CacheConstants.CurrencyList);
                if (currencies.IsNullOrEmpty())
                {
                    currencies = await currencyQuery
                        .GetQuery(new CurrencyQueryFilter())
                        .ToListAsync();
                    await cacheOperation.StoreAsync(CacheConstants.CurrencyList, currencies);
                }

                return Response<List<CurrencyDto>>.Success(currencies, currencies.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<CurrencyDto>>.BadRequestError(
                    $"Error while retrieving currencies.");
            }
        }

        public async Task<Response<List<DeliveryDto>>> GetDeliveriesAsync(DeliveryCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<DeliveryQueryCriteria>(criteria);
                var deliveryContacts = await deliveryQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();

                deliveryContacts = deliveryContacts
                    .DistinctBy(d => new { d.ContactUserName })
                    .OrderBy(d => d.ContactUserName)
                    .ToList();

                return Response<List<DeliveryDto>>.Success(deliveryContacts, deliveryContacts.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DeliveryDto>>.BadRequestError(
                    $"Error while retrieving delivery contacts.");
            }
        }
    }
}