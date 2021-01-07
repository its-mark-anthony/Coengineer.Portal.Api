using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public interface IEntityServiceBase<TDbContext, TDbEntity, TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria>
        where TDbContext: DbContextBase
        where TDbEntity: DbEntityBase, new()
        where TEntityDto: EntityBaseDto, new()
        where TEntityDetailsDto: EntityBaseDto, new()
        where TCreateDto: class, new()
        where TUpdateDto: class, new()
        where TCriteria: ISearchCriteria
    {
        // Single entity
        ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(TEntity data);
        ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(ResponseStatusCode statusCode, TEntity data);

        ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(params ErrorBase[] errors);
        ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors);

        // Collection entities
        ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(List<TEntity> data, int totalCount);
        ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(ResponseStatusCode statusCode, List<TEntity> data, int totalCount);

        ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(params ErrorBase[] errors);
        ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors);

        // Common database operations
        Task<ServiceCollectionResponse<TEntityDto>> GetEntitiesAsync(DbRequest<TCriteria> request);
        Task<ServiceEntityResponse<TEntityDetailsDto>> GetEntityAsync(Guid id);
        Task<ServiceEntityResponse<TEntityDetailsDto>> CreateEntityAsync(TCreateDto createEntity);
        Task<ServiceEntityResponse<TEntityDetailsDto>> UpdateEntityAsync(Guid id, TUpdateDto updateEntity);
        Task<ServiceEntityResponse<TEntityDetailsDto>> DeleteEntityAsync(Guid id);
    }
}
