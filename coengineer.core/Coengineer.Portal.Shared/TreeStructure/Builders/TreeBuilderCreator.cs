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
        private readonly Comparison<TEntity> SortFunc;

        public TreeBuilderCreator(
            Func<TEntity, TResult> transformFunc,
            Func<TEntity, bool> isParentFunc,
            Func<TEntity, TEntity, bool> findChildFunc,
            Action<TResult, TResult> addChildFunc,
            Comparison<TEntity> sortFunc = null)
        {
            TransformFunc = transformFunc;
            IsParentFunc = isParentFunc;
            FindChildFunc = findChildFunc;
            AddChildFunc = addChildFunc;
            SortFunc = sortFunc;
        }

        public IList<TResult> Results { get; private set; }

        public void BuildStructure(IList<TEntity> entities)
        {
            Results = new List<TResult>();
            if (entities.IsNullOrEmpty()) return;

            // Convert flat records to tree items
            var flatRecords = entities.ToList();
            var flatTreeRecords = ConvertFlatRecordsToTreeItems(flatRecords)?.ToList();
            if (SortFunc != null)
                flatTreeRecords?.Sort((first, second) => SortFunc(first.Data, second.Data));

            // Get all parents and remove it from the entity list
            var treeNodes = BuildTreeNodes(flatTreeRecords);

            var treeResults = new List<TResult>();
            treeNodes.parentNodes.ToList().ForEach(treeRecord => {
                var result = BuildChildrenTreeResult(treeRecord, treeNodes.childNodes);
                treeResults.Add(result);
            });

            Results = treeResults;
        }

        private (IList<TreeNode<TEntity>> parentNodes, IList<TreeNode<TEntity>> childNodes) BuildTreeNodes(
            IList<TreeNode<TEntity>> flatNodes)
        {
            if (flatNodes.IsNullOrEmpty()) return (null, null);

            var flatParentNodes = GetParentTreeItems(flatNodes)?.ToList();
            var flatChildNodes = flatNodes.ToList();

            foreach (var record in flatParentNodes)
            {
                var parentTreeFound = flatParentNodes
                    .Find(treeRecord => treeRecord.Id == record.Id);
                if (parentTreeFound == null) continue;

                flatChildNodes.Remove(parentTreeFound);
            }
            return (flatParentNodes, flatChildNodes);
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

            if (SortFunc != null)
                childrenNodes?.Sort((first, second) => SortFunc(first.Data, second.Data));

            childrenNodes?.ForEach(childNode =>
            {
                var childResult = BuildChildrenTreeResult(childNode, targetNodes);
                AddChildFunc(parentResult, childResult);
            });

            return parentResult;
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
