using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class DepartmentService
        : EntityServiceBase<AdministrationDbContext>, IDepartmentService
    {
        private readonly IDepartmentListQuery _listQuery;

        public DepartmentService(
            AdministrationDbContext context,
            ILogger<DepartmentService> logger,
            IMapper mapper,
            IDepartmentListQuery listQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
        }

        public async Task<Response<List<DepartmentDto>>> GetDepartmentsAsync(
            DepartmentsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<DepartmentListCriteria>(criteria);
                var departments = await _listQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();
                var totalCount = _listQuery.GetTotalCount();

                return Response<List<DepartmentDto>>.Success(departments, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<DepartmentDto>>.BadRequestError(
                    $"Error while retrieving departments.");
            }
        }
    }
}
