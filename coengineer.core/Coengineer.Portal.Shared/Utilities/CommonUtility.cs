using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using NodaTime;

namespace Coengineer.Portal.Shared
{
    public class CommonUtility
    {
        public static IEnumerable<ApprovalStatus> GetUnsubmittedStatuses(EntityType entityType = EntityType.None)
        {
            var statuses = new List<ApprovalStatus>()
            {
                ApprovalStatus.None,
                ApprovalStatus.Drafted,
                ApprovalStatus.Reopened,
            };

            if (!entityType.Equals(EntityType.Timeoff))
                statuses.Add(ApprovalStatus.Cancelled);

            return statuses;
        }

        /// <summary>
        /// Entity Types that uses the Entity Module Approval Path table
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<EntityType> GetEntityModuleApprovalPathTypes()
        {
            return new List<EntityType>()
            {
                EntityType.Procurement,
                EntityType.Invoice,
            };
        }

        /// <summary>
        /// Converts dynamic object to its corresponding class
        /// </summary>
        /// <param name="dynamicData">Dynamic input data</param>
        public static TObject ConvertDynamicToObject<TObject>(dynamic dynamicData)
            where TObject : new()
        {
            if (dynamicData is null) return new TObject();

            var options = SerializerUtility.GetJsonSerializerOptions();
            string rawJsonString = JsonSerializer.Serialize(dynamicData, options);
            return rawJsonString.DeserializeEntity<TObject>();
        }

        /// <summary>
        /// Converts the data based on provided type
        /// </summary>
        /// <param name="propertyType">Type of the property to be converted</param>
        /// <param name="rawObject">Raw object data</param>
        public static TObject ConvertDataByType<TObject>(Type propertyType, object rawObject)
        {
            if (Equals(rawObject, null)) return default;

            var actualObjectValue = rawObject;
            if (Equals(propertyType, typeof(Instant)) || Equals(propertyType, typeof(Instant?)))
            {
                actualObjectValue = NodatimeUtility.ConvertStringToInstant(rawObject.ToString());
                return (TObject)actualObjectValue;
            }

            if (propertyType.IsEnum || propertyType.IsNullableEnum())
            {
                return (TObject)rawObject.ToString().ToEnum(propertyType);
            }

            // Convert common objects suchs as from string to Int, Double, Float, Boolean, etc...
            var objectMethod = propertyType
                .GetUnderlyingType()
                .GetMethod("Parse", new[] { typeof(string) });
            if (!Equals(objectMethod, null))
            {
                actualObjectValue = objectMethod
                    .Invoke(propertyType.GetConstructor(Type.EmptyTypes), 
                        new object[] { rawObject.ToString() });
            }
            return (TObject)actualObjectValue;
        }

        /// <summary>
        /// Converts record to display string representation
        /// </summary>
        /// <param name="record">Record where the property or value can be obtained</param>
        /// <param name="propertyInfo">Property information</param>
        public static string ConvertRecordDisplayString<TObject>(TObject record, PropertyInfo propertyInfo)
        {
            if (Equals(propertyInfo, null)) return null;

            var propertyType = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;
            var propertyValue = propertyInfo.GetValue(record);
            if (Equals(propertyValue, null)) return null;

            if (Equals(propertyType, typeof(Instant)) || Equals(propertyType, typeof(Instant?)))
            {
                var instantValue = (Instant)propertyValue;
                return NodatimeUtility.ConvertToDateString(instantValue);
            }

            if (Equals(propertyType, typeof(LocalTime)) || Equals(propertyType, typeof(LocalTime?)))
            {
                var localTimeValue = (LocalTime)propertyValue;
                return NodatimeUtility.ConvertToLocatimeString(localTimeValue);
            }
            return propertyValue?.ToString();
        }

        /// <summary>
        /// Get all enum values
        /// </summary>
        /// <typeparam name="TValue">Type of enum to be obtained</typeparam>
        public static ICollection<TValue> GetEnumValues<TValue>()
        {
            return Enum.GetValues(typeof(TValue))
                .Cast<TValue>()
                .ToList();
        }

        /// <summary>
        /// Add a Time Stamp for the file
        /// </summary>
        /// <param name="filename">File name of the file</param>
        /// <returns></returns>
        public static string AddTimeStamp(string filename)
        {
            var name = Path.GetFileNameWithoutExtension(filename);
            var extension = Path.GetExtension(filename);

            return $"{name}-{NodatimeUtility.GetTimestamp()}{extension}";
        }

        /// <summary>
        /// Get TimeStamp Now encoded
        /// </summary>
        /// <returns></returns>
        public static string GetTimeStampHashCode()
        {
            var timestamp = Instant
                .FromDateTimeOffset(DateTimeOffset.Now)
                .ToDateTimeOffset()
                .ToString("yyyyMMdd");
            return HashIdUtility.GenerateRandomHash(Convert.ToInt64(timestamp));
        }

        /// <summary>
        /// Apply Format of Order No.
        /// </summary>
        /// <param name="prefix">Prefix</param>
        /// <param name="sequenceCode">Sequence Code</param>
        /// <returns></returns>
        public static string FormatOrderNo(string prefix, string sequenceCode)
        {
            return $"{prefix}-{sequenceCode}";
        }
    }
}
