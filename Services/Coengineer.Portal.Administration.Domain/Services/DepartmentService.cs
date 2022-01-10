using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class DepartmentService
        : EntityServiceBase<AdministrationDbContext>, IDepartmentService
    {
        public DepartmentService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper) { }

        public async Task<Response<List<DepartmentDto>>> GetDepartmentsAsync(
            Request<DepartmentsCriteria> request)
        {
            var query = new GetDepartmentsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<DepartmentDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<DepartmentDto>>(response.Data);
            return Response<List<DepartmentDto>>.Success(mappedEntities, response.TotalCount);
        }
    }
}
