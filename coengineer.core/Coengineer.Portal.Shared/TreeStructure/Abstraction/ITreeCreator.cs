using System.Collections.Generic;

namespace Coengineer.Portal.Shared
{
    public interface ITreeCreator<TEntity, TResult>
    {
        IList<TResult> Results { get; }
        void BuildStructure(IList<TEntity> entities);
    }
}
