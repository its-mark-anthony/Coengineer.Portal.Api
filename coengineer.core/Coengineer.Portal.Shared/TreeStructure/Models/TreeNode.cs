using System;

namespace Coengineer.Portal.Shared
{
    public class TreeNode<TEntity>
    {
        public Guid Id { get; set; }
        public TEntity Data { get; set; }
    }
}
