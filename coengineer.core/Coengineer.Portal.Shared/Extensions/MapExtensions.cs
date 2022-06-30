using System;
using System.Linq;
using System.Reflection;

namespace Coengineer.Portal.Shared
{
    public static class MapExtensions
    {
        public static void MapProperties<TSource, TDestination>(this TSource source, TDestination destination, bool ignoreNull = false)
        {
            if (source == null && destination == null)
            {
                return;
            }

            var sourceProperties = source.GetType().GetProperties().ToList();
            var destinationProperties = destination.GetType().GetProperties().ToList();

            foreach (PropertyInfo sourceProperty in sourceProperties)
            {
                PropertyInfo destinationProperty = destinationProperties.Find(item => item.Name == sourceProperty.Name);
                if (destinationProperty == null)
                {
                    continue;
                }

                try
                {
                    var rawValue = sourceProperty.GetValue(source, null);
                    var sourceValue = CommonUtility.ConvertDataByType<object>(sourceProperty.PropertyType, rawValue);
                    if (ignoreNull && sourceValue == null)
                    {
                        continue;
                    }
                    destinationProperty.SetValue(destination, sourceValue, null);
                }
                catch (Exception)
                {
                    // Ignore and do nothing.
                }
            }
        }

        public static TDestination MapProperties<TDestination>(this object source)
            where TDestination : class, new()
        {
            var destination = Activator.CreateInstance<TDestination>();
            MapProperties(source, destination, false);

            return destination;
        }
    }
}
