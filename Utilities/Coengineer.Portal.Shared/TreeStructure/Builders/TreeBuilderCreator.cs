using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Shared
{
    public class TreeBuilderCreator<TEntity, TResult> : ITreeCreator<TEntity, TResult>
    {
        private readonly Func<TEntity, TResult> TransformFunc;
        private readonly Func<TEntity, bool> IsParentFunc;
        private readonly Func<TEntity, TEntity, bool> FindChildFunc;
        private readonly Action<TResult, TResult> AddChildFunc;

        public TreeBuilderCreator(
            Func<TEntity, TResult> transformFunc,
            Func<TEntity, bool> isParentFunc,
            Func<TEntity, TEntity, bool> findChildFunc,
            Action<TResult, TResult> addChildFunc)
        {
            TransformFunc = transformFunc;
            IsParentFunc = isParentFunc;
            FindChildFunc = findChildFunc;
            AddChildFunc = addChildFunc;
        }

        public IList<TResult> Results { get; private set; }

        public void BuildStructure(IList<TEntity> entities)
        {
            if (entities.IsNullOrEmpty()) return;

            // Convert flat records to tree items
            var flatRecords = entities.ToList();
            var flatTreeRecords = ConvertFlatRecordsToTreeItems(flatRecords);

            // Get all parents and remove it from the entity list
            var treeRecords = BuildParentTreeNodes(ref flatTreeRecords);

            var treeResults = new List<TResult>();
            treeRecords.ToList().ForEach(treeRecord => {
                var result = BuildChildrenTreeResult(treeRecord, flatTreeRecords);
                treeResults.Add(result);
            });

            Results = treeResults;
        }

        private IList<TreeNode<TEntity>> BuildParentTreeNodes(
            ref IList<TreeNode<TEntity>> flatNodes)
        {
            if (flatNodes.IsNullOrEmpty()) return null;

            var flatParentTreeRecords = GetParentTreeItems(flatNodes)?.ToList();

            foreach (var record in flatParentTreeRecords)
            {
                var parentTreeFound = flatParentTreeRecords
                    .Find(treeRecord => treeRecord.Id == record.Id);
                if (parentTreeFound == null) continue;

                flatNodes.Remove(parentTreeFound);
            }
            return flatParentTreeRecords;
        }

        private TResult BuildChildrenTreeResult(
                    TreeNode<TEntity> parentNode,
                    IList<TreeNode<TEntity>> targetNodes)
        {
            if (parentNode == null) return default;

            var parentResult = TransformFunc(parentNode.Data);
            var childrenNodes = targetNodes
                .Where(node => FindChildFunc(parentNode.Data, node.Data))
                .ToList();

            childrenNodes?.ForEach(childNode =>
            {
                var childResult = BuildChildrenTreeResult(childNode, targetNodes);
                AddChildFunc(parentResult, childResult);
            });

            return parentResult;

            //targetNodes.ToList().ForEach(targetNode =>
            //{
            //    if (treeBuilder.FindParentFunc(parentNode.Data, targetNode.Data))
            //    {
            //        var childResult = treeBuilder.TransformFunc(targetNode.Data);
            //        treeBuilder.AddChildFunc(parentResult, childResult);

            //        BuildChildrenTreeResult(targetNode, targetNodes);
            //        return;
            //    }
            //});
        }

        private IList<TreeNode<TEntity>> GetParentTreeItems(
            IList<TreeNode<TEntity>> entities) => entities
                ?.Where(entity => IsParentFunc(entity.Data))
                .ToList();

        private IList<TreeNode<TEntity>> ConvertFlatRecordsToTreeItems(
            IList<TEntity> flatRecords)
        {
            var convertedRecords = new List<TreeNode<TEntity>>();
            flatRecords.ToList().ForEach(flatRecord =>
            {
                var treeItem = new TreeNode<TEntity>()
                {
                    Id = Guid.NewGuid(),
                    Data = flatRecord
                };
                convertedRecords.Add(treeItem);
            });

            return convertedRecords;
        }
    }
}
