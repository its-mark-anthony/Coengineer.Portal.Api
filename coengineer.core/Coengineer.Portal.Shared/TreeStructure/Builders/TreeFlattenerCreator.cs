using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Shared
{
    public class TreeFlattenerCreator<TEntity, TResult> : ITreeCreator<TEntity, TResult>
    {
        private readonly Func<TEntity, TResult> TransformFunc;
        private readonly Func<TEntity, IList<TEntity>> GetChildrenFunc;
        private readonly Comparison<TEntity> SortFunc;

        public TreeFlattenerCreator(
            Func<TEntity, TResult> transformFunc,
            Func<TEntity, IList<TEntity>> getChildrenFunc,
            Comparison<TEntity> sortFunc = null)
        {
            TransformFunc = transformFunc;
            GetChildrenFunc = getChildrenFunc;
            SortFunc = sortFunc;
        }

        public IList<TResult> Results { get; private set; }

        public void BuildStructure(IList<TEntity> entities)
        {
            if (entities.IsNullOrEmpty()) return;

            if (SortFunc != null)
                entities.ToList().Sort((first, second) => SortFunc(first, second));

            var flattenRecords = entities
                .SelectMany(entity =>
                {
                    var children = GetChildrenFunc(entity).ToList();
                    var extractedChildren = ExtractChildrenNodes(entity, children);
                    var extractedResults = extractedChildren.Select(child => TransformFunc(child));
                    return extractedResults;
                })
                .ToList();

            Results = flattenRecords;
        }
        
        public IList<TEntity> ExtractChildrenNodes(TEntity currentNode, IList<TEntity> entities)
        {
            if (currentNode == null) return new List<TEntity>();

            var extractedEntities = new List<TEntity>();

            entities?.ToList().ForEach(child =>
            {
                extractedEntities.Add(child);

                var children = GetChildrenFunc(child).ToList();
                var extractedChildren = ExtractChildrenNodes(child, children);
                extractedEntities.AddRange(extractedChildren);
            });

            if (SortFunc != null)
                extractedEntities?.Sort((first, second) => SortFunc(first, second));

            return extractedEntities;
        }
    }
}
