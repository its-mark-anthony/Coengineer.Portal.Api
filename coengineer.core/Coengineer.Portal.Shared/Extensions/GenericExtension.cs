using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Coengineer.Portal.Shared
{
    public static class GenericExtension
    {
        public static bool IsGenericList(this object o)
        {
            var oType = o.GetType();
            return (oType.IsGenericType && (oType.GetGenericTypeDefinition() == typeof(List<>)));
        }

        /// <summary>
        /// Copies the properties from source into destination.
        /// </summary>
        /// <typeparam name="TSource">The source type.</typeparam>
        /// <typeparam name="TDestination">The destination type.</typeparam>
        /// <param name="source">The source object.</param>
        /// <param name="dest">The destination object.</param>
        public static void CopyPropertiesTo<TSource, TDestination>(this TSource source, TDestination dest)
        {
            var plistsource = from prop1 in typeof(TSource).GetProperties() where prop1.CanRead select prop1;
            var plistdest = from prop2 in typeof(TDestination).GetProperties() where prop2.CanWrite select prop2;

            foreach (PropertyInfo destprop in plistdest)
            {
                var sourceprops = plistsource.Where((p) => p.Name == destprop.Name &&
                  destprop.PropertyType.IsAssignableFrom(p.PropertyType));
                foreach (PropertyInfo sourceprop in sourceprops)
                { // should only be one
                    destprop.SetValue(dest, sourceprop.GetValue(source, null), null);
                }
            }
        }
    }
}
