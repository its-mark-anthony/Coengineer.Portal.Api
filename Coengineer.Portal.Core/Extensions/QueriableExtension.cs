using System;
using System.Collections.Generic;
using System.Linq;
using LinqKit;
using NodaTime;

namespace Coengineer.Portal.Core.Extensions
{
    public static class QueriableExtension
    {
        // TODO: For reference
        //public static IQueryable<T> DynamicSearch<T>(this IQueryable<T> query, DbRequest request)
        //{
        //    var builder = PredicateBuilder.New<T>(data => true);

        //    foreach (var searchTerm in request.SearchQueries)
        //    {
        //        var propertyInfo = typeof(T).GetProperty(searchTerm.Key.ToPascalCase());
        //        if (propertyInfo == null)
        //            throw new ArgumentOutOfRangeException($"{ typeof(T).Name } doesn't have the property with name: { searchTerm.Key }.");

        //        string queryRawString = searchTerm.Queries.GetRawText();
        //        switch (searchTerm.Type)
        //        {
        //            case "string":
        //                {
        //                    var list = queryRawString.DeserializeEntity<List<string>>();
        //                    var orBuilder = PredicateBuilder.New<T>(data => false);
        //                    foreach (var searchValue in list)
        //                        orBuilder.Or(data => propertyInfo.GetValue(data, null).ToString() == searchValue);
        //                    builder.And(orBuilder);
        //                }
        //                break;

        //            case "date":
        //                {
        //                    var list = queryRawString.DeserializeEntity<List<LocalDateTime>>();
        //                    var orBuilder = PredicateBuilder.New<T>(data => false);
        //                    foreach (var searchValue in list)
        //                        orBuilder.Or(data => propertyInfo.GetValue(data, null).ToString() == searchValue.ToString());
        //                    builder.And(orBuilder);
        //                }
        //                break;

        //            case "daterange":
        //                {
        //                    var list = queryRawString.DeserializeEntity<List<LocalDateTime>>();
        //                    if (list.Count() != 2)
        //                        throw new ArgumentOutOfRangeException($"Type daterange should have a value of two dates (from and to).");
        //                }
        //                break;

        //            case "int":
        //                {
        //                    var list = queryRawString.DeserializeEntity<List<int>>();
        //                }
        //                break;

        //            case "intrange":
        //                {
        //                    var list = queryRawString.DeserializeEntity<List<int>>();
        //                    if (list.Count() != 2)
        //                        throw new ArgumentOutOfRangeException($"Type intrange should have a value of two int (from and to).");
        //                }
        //                break;

        //            case "guid":
        //                {
        //                    var list = queryRawString.DeserializeEntity<List<Guid>>();
        //                }
        //                break;

        //            default:
        //                throw new ArgumentOutOfRangeException($"Dynamic Query Search doesn't cater the type { searchTerm.Type }");
        //        }
        //    }

        //    return query.Where(builder);
        //}
    }
}
