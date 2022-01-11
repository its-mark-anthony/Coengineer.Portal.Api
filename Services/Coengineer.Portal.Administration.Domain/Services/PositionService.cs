using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class PositionService
        : EntityServiceBase<AdministrationDbContext>, IPositionService
    {
        public PositionService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper) { }

        public async Task<Response<List<PositionDto>>> GetPositionsAsync(
            Request<PositionsCriteria> request)
        {
            var query = new GetPositionsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<PositionDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<PositionDto>>(response.Data);
            return Response<List<PositionDto>>.Success(mappedEntities, response.TotalCount);
        }
    }
}
