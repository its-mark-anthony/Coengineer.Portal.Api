using System;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    [Obsolete("Use DbQueryBase2 instead.")]
    public abstract class DbQueryBase<TEntity>
        where TEntity : class, new()
    {
        public virtual async Task<DbResult<TEntity>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();

                var chainQueryResult = RequestQueryChain<TEntity>.CreateInstance()
                    .ProcessRequestQuery(new RequestQueryInfo<TEntity>(GetType(), resultQuery, 1));
                return DbResult<TEntity>.Success(chainQueryResult.Data, chainQueryResult.TotalCount);
            }
            catch (DatabaseAccessException exception)
            {
                return DbResult<TEntity>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return DbResult<TEntity>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        // TODO: Complete this
        //public virtual IEnumerable<TTreeEntity> LoadTreeEntity<TTreeEntity>(
        //    IEnumerable<TTreeEntity> treeEntities,
        //    string branchFieldName,
        //    string parentIdFieldName,
        //    string orderFieldName)
        //    where TTreeEntity : DbEntityBase, new()
        //{
        //    var entityTable = _context.Set<TTreeEntity>();

        //    treeEntities = treeEntities
        //        .AsQueryable()
        //        .ToOrderedHashset(a => a.GetType().GetProperty(orderFieldName))
        //        .AsQueryable();

        //    foreach (var treeEntity in treeEntities)
        //    {
        //        var branches = entityTable.Where(branch => (Guid)branch.GetType().GetProperty(parentIdFieldName).GetValue(branch) == treeEntity.Id);
        //        treeEntity.GetType().GetProperty(branchFieldName).SetValue(treeEntity, branches);
        //    }

        //    return treeEntities;
        //}

        protected abstract Task<TEntity> PerformQueryAsync();
    }
}
