using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Domain
{
    public class EntityServiceBase : IEntityServiceBase
    {
        protected AuthDbContext DbContext { get; }
        protected IMapper Mapper { get; }
        protected ILogger<EntityServiceBase> Logger { get; }

        public EntityServiceBase(
            AuthDbContext dbContext, 
            IMapper mapper, 
            ILogger<EntityServiceBase> logger)
        {
            DbContext = dbContext;
            Mapper = mapper;
            Logger = logger;
        }
    }
}
