using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class TreeNode<TValue>
    {
        public readonly string Id;
        public TreeNode<TValue> Parent { get; set; }
        public TValue Value { get; set; }

        private readonly Dictionary<string, TreeNode<TValue>> children;

        public TreeNode(string id, TValue value)
        {
            Id = id;
            Value = value;
            children = new Dictionary<string, TreeNode<TValue>>();
        }

        public void Add(TreeNode<TValue> item)
        {
            var hasParent = item.Parent != null;
            if (hasParent)
            {
                // We need to remove it from the attached parent so it wont overlapped with the others
                item.Parent.children.Remove(item.Id);
            }

            item.Parent = this;
            children.Add(item.Id, item);
        }

        public List<TreeNode<TValue>> GetChildren()
        {
            return children.Select(item => item.Value).ToList();
        }
    }
}
