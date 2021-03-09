using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class DepartmentService
        : EntityServiceBase<AdministrationDbContext>, IDepartmentService
    {
        public DepartmentService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public async Task<ServiceCollectionResponse<DepartmentDto>> GetEntitiesAsync(
            DbRequest<DepartmentsCriteria> request)
        {
            var query = new GetDepartmentsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<DepartmentDto>(error);
            }

            var mappedEntities = Mapper.Map<List<DepartmentDto>>(response.Result);
            return ResponseCollection(mappedEntities, response.TotalCount);
        }
    }
}
