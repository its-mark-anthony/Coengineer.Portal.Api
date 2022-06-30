using AutoMapper;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public static class AutoMapperExtension
    {
        /// <summary>
        /// Map patchable members to destination entity.
        /// </summary>
        /// <typeparam name="TSource">The source's type.</typeparam>
        /// <typeparam name="TDestination">The destination's type.</typeparam>
        /// <param name="mapper">The mapper to be extended.</param>
        public static void ForPatchableMembers<TSource, TDestination>(this IMappingExpression<TSource, TDestination> mapper)
            where TSource : IPatchable
        {
            mapper.ForAllMembers((opt) => opt.Condition((src, dest, srcMember) =>
            {
                var memberName = opt.DestinationMember.Name;
                var sourceProperty = src.GetType().GetProperty(memberName);

                // We don't want to consider srcMember value because it is always default based on destination type
                var sourceValue = sourceProperty?.GetValue(src, null);
                return sourceValue != null;
            }));
        }
    }
}
