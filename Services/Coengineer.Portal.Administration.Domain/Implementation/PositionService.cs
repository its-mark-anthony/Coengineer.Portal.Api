using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class PositionService
        : EntityServiceBase<AdministrationDbContext>, IPositionService
    {
        public PositionService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public async Task<ServiceCollectionResponse<PositionDto>> GetEntitiesAsync(
            DbRequest<PositionsCriteria> request)
        {
            var query = new GetPositionsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseCollectionError<PositionDto>(error);
            }

            var mappedEntities = Mapper.Map<List<PositionDto>>(response.Result);
            return ResponseCollection(mappedEntities, response.TotalCount);
        }
    }
}
