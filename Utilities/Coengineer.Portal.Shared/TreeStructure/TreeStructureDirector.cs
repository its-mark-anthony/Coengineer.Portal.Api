using System.Collections.Generic;

namespace Coengineer.Portal.Shared
{
    public class TreeStructureDirector<TEntity, TResult>
    {
        private readonly ITreeCreator<TEntity, TResult> treeCreator;

        public TreeStructureDirector(
            ITreeCreator<TEntity, TResult> treeCreator)
        {
            this.treeCreator = treeCreator;
        }

        public IList<TResult> TransformTreeNodes(IList<TEntity> entities)
        {
            if (treeCreator == null) return new List<TResult>();

            treeCreator.BuildStructure(entities);
            return treeCreator.Results ?? new List<TResult>();
        }
    }
}
