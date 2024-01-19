using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Coengineer.Portal.Caching;

namespace Coengineer.Portal.Administration.Domain
{
    public class LookupService
        : EntityServiceBase<AdministrationDbContext>, ILookupService
    {
        private readonly ICacheOperation _cacheOperation;

        private readonly IApprovalPathListQuery _approvalPathQuery;
        private readonly IClientQuery _clientQuery;
        private readonly IProjectClientContractListQuery _contractQuery;
        private readonly IDepartmentListQuery _departmentQuery;
        private readonly IPositionListQuery _positionQuery;
        private readonly IProjectBudgetListQuery _projectBudgetQuery;
        private readonly IProjectListQuery _projectQuery;
        private readonly IProjectTaskListQuery _projectTaskQuery;
        private readonly IProjectClientPurchaseOrderListQuery _purchaseOrderQuery;
        private readonly IUserListQuery _userQuery;
        private readonly IContactListQuery _contactQuery;
        private readonly IVendorQuery _vendorQuery;
        private readonly ICurrencyQuery currencyQuery;
        private readonly IProjectUserFavoriteQuery projectUserFavoriteQuery;

        public LookupService(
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
            IProjectUserFavoriteQuery projectUserFavoriteQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _cacheOperation = cacheOperation;
            _approvalPathQuery = approvalPathQuery;
            _clientQuery = clientQuery;
            _contractQuery = contractQuery;
            _departmentQuery = departmentQuery;
            _positionQuery = positionQuery;
            _projectBudgetQuery = projectBudgetQuery;
            _projectQuery = projectQuery;
            _projectTaskQuery = projectTaskQuery;
            _purchaseOrderQuery = purchaseOrderQuery;
            _userQuery = userQuery;
            _contactQuery = contactQuery;
            _vendorQuery = vendorQuery;
            this.currencyQuery = currencyQuery;
            this.projectUserFavoriteQuery = projectUserFavoriteQuery;
        }

        public async Task<Response<List<ApprovalPathDto>>> GetApprovalPathsAsync()
        {
            try
            {
                var approvalPaths = await _approvalPathQuery
                    .GetQuery(new ApprovalPathListCriteria())
                    .Cast<ApprovalPathDto>()
                    .ToListAsync();
                var totalCount = _approvalPathQuery.GetTotalCount();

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
                var companies = await _clientQuery
                    .GetQuery(new ClientQueryCriteria { ShowAllByTenant = true })
                    .Cast<ClientDto>()
                    .ToListAsync();
                var totalCount = _clientQuery.GetTotalCount();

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
                var contracts = await _contractQuery
                    .GetQuery(new ProjectClientContractListCriteria() { ProjectId = projectId })
                    .ToListAsync();
                var totalCount = _contractQuery.GetTotalCount();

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
                var departments = await _departmentQuery
                    .GetQuery(new DepartmentListCriteria())
                    .ToListAsync();
                var totalCount = _departmentQuery.GetTotalCount();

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
                var positions = await _positionQuery
                    .GetQuery(new PositionListCriteria())
                    .ToListAsync();
                var totalCount = _positionQuery.GetTotalCount();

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
                var budgets = await _projectBudgetQuery
                    .GetQuery(new ProjectBudgetListCriteria() { ProjectId = projectId })
                    .ToListAsync();
                var totalCount = _projectBudgetQuery.GetTotalCount();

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
                var projects = await _cacheOperation.GetAsync<List<ProjectDto>>(CacheConstants.ProjectList);
                if (projects.IsNullOrEmpty())
                {
                    projects = await Task.Run(() => _projectQuery.GetQuery(new ProjectListCriteria()
                    {
                        ShowNotClosedProject = true,
                        ShowAllProjects = true,
                        ShowAllByTenant = true,
                    }).Cast<ProjectDto>().ToList());
                    await _cacheOperation.StoreAsync(CacheConstants.ProjectList, projects);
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
                var purchaseOrders = await Task.Run(() => _purchaseOrderQuery
                    .GetQuery(new ProjectClientPurchaseOrderListCriteria() { ProjectId = projectId })
                    .ToList());

                var totalCount = _purchaseOrderQuery.GetTotalCount();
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
                var tasks = await _projectTaskQuery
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

                var totalCount = _projectTaskQuery.GetTotalCount();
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
                var userList = await _userQuery
                    .GetQuery(new UserListCriteria() { IsActive = new List<bool> { true } })
                    .ToListAsync();
                var totalCount = _userQuery.GetTotalCount();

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
                var contactList = await Task.Run(() => _contactQuery
                    .GetQuery(listCriteria)
                    .ToList());
                var totalCount = _userQuery.GetTotalCount();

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
                var vendors = await _vendorQuery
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
                var projects = await _cacheOperation.GetAsync<List<ProjectDto>>(CacheConstants.ProjectList);
                if (projects.IsNullOrEmpty())
                {
                    projects = await Task.Run(() => _projectQuery.GetQuery(new ProjectListCriteria()
                    {
                        ShowNotClosedProject = true,
                        ShowAllProjects = true,
                        ShowAllByTenant = true,
                    }).Cast<ProjectDto>().ToList());
                    await _cacheOperation.StoreAsync(CacheConstants.ProjectList, projects);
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

        public async Task<Response<List<CurrencyDto>>> GetCurrenciesAsync()
        {
            try
            {
                var currencies = await _cacheOperation.GetAsync<List<CurrencyDto>>(CacheConstants.CurrencyList);
                if (currencies.IsNullOrEmpty())
                {
                    currencies = await currencyQuery
                        .GetQuery(new CurrencyQueryFilter())
                        .ToListAsync();
                    await _cacheOperation.StoreAsync(CacheConstants.CurrencyList, currencies);
                }

                return Response<List<CurrencyDto>>.Success(currencies, currencies.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<CurrencyDto>>.BadRequestError(
                    $"Error while retrieving clients.");
            }
        }
    }
}
