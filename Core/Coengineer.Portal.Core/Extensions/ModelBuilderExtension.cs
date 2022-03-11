using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;
using System;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public static class ModelBuilderExtension
    {
        /// <summary>
        /// Use Snake Casing ing all entities
        /// </summary>
        public static void UseSnakeCase(this ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entity.GetTableName().ToSnakeCase();
                var schema = entity.GetSchema();
                var storeObjectIdentifier = StoreObjectIdentifier.Table(tableName, schema);

                entity.SetTableName(tableName);

                foreach (var property in entity.GetProperties())
                    property.SetColumnName(property.GetColumnName(storeObjectIdentifier).ToSnakeCase());

                foreach (var key in entity.GetKeys())
                    key.SetName(key.GetName().ToSnakeCase());

                foreach (var key in entity.GetForeignKeys())
                    key.SetConstraintName(key.GetConstraintName().ToSnakeCase());

                foreach (var index in entity.GetIndexes())
                    index.SetDatabaseName(index.GetDatabaseName().ToSnakeCase());
            }
        }

        /// <summary>
        /// Configures Nodatime Data Types
        /// </summary>
        public static void ConfigureNodaTime(this ModelBuilder modelBuilder)
        {
            var instantValueConverter = new ValueConverter<Instant, DateTimeOffset>(
                instant => instant.ToDateTimeOffset(),
                dateTimeOffset => Instant.FromDateTimeOffset(dateTimeOffset));

            var localTimeValueConverter = new ValueConverter<LocalTime, string>(
                localTime => localTime.ToString(ApiConstants.DefaultTimeFormat, null),
                stringTime => NodatimeUtility.ConvertStringToLocalTime(stringTime));

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var offsetDateTimeProperties = entity.ClrType.GetProperties()
                    .Where(clrProperty => clrProperty.PropertyType == typeof(Instant)
                        || clrProperty.PropertyType == typeof(Instant?));
                foreach (var property in offsetDateTimeProperties)
                {
                    var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);
                    entityTypeBuilder
                        .Property(property.Name)
                        .HasConversion(instantValueConverter);
                }

                var offsetTimeProperties = entity.ClrType.GetProperties()
                    .Where(clrProperty => clrProperty.PropertyType == typeof(LocalTime)
                        || clrProperty.PropertyType == typeof(LocalTime?));
                foreach (var property in offsetTimeProperties)
                {
                    var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);
                    entityTypeBuilder
                        .Property(property.Name)
                        .HasConversion(localTimeValueConverter);
                }
            }
        }

        /// <summary>
        /// Configures object type elements
        /// </summary>
        public static void ConfigureObjectTypes(this ModelBuilder modelBuilder)
        {
            var objectConverter = new ValueConverter<object, string>(
                objectValue => objectValue.SerializeEntity(),
                stringValue => stringValue.DeserializeEntity<object>());

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var objectTypeProps = entity.ClrType.GetProperties()
                    .Where(clrProperty => clrProperty.PropertyType == typeof(object));

                foreach (var property in objectTypeProps)
                {
                    var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);
                    entityTypeBuilder
                        .Property(property.Name)
                        .HasConversion(objectConverter);
                }
            }
        }

        /// <summary>
        /// Execute Seeds that implements IDbSeed interface
        /// </summary>
        public static void ExecuteSeedInterfaces(this ModelBuilder modelBuilder)
        {
            var seedInterfaces = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(item => item.GetTypes())
                .Where(itemType => itemType.GetInterface(typeof(IDbSeed<>).Name) != null
                    && itemType.IsClass)
                .ToList();

            if (!Equals(seedInterfaces, null))
            {
                seedInterfaces.ForEach(entitySeedType =>
                {
                    var seedDataMethod = entitySeedType.GetMethod(nameof(IDbSeed<dynamic>.SeedData));
                    var entitySeedInstance = Activator.CreateInstance(entitySeedType);
                    seedDataMethod.Invoke(entitySeedInstance, new object[] { modelBuilder });
                });
            }
        }

        /// <summary>
        /// Registers all entity configuration within the assembly
        /// </summary>
        public static void RegisterEntityConfigurations(this ModelBuilder modelBuilder)
        {
            var entityConfigurations = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(item => item.GetTypes())
                .Where(itemType => itemType.GetInterface(typeof(IEntityTypeConfiguration<>).Name) != null
                    && itemType.IsClass)
                .ToList();

            if (entityConfigurations.IsNullOrEmpty()) { return; }

            entityConfigurations.ForEach(entityConfiguration =>
            {
                var applyConfigurationMethod = modelBuilder
                    .GetType()
                    .GetMethods()
                    .FirstOrDefault(method =>
                        method.Name == "ApplyConfiguration" &&
                        method.IsGenericMethod);

                if (applyConfigurationMethod == null) { return; }

                var entityConfigurationInstance = Activator.CreateInstance(entityConfiguration);
                var type = entityConfiguration.GetInterfaces().FirstOrDefault().GetGenericArguments();
                var method = applyConfigurationMethod.MakeGenericMethod(type);
                method.Invoke(modelBuilder, new[] { entityConfigurationInstance });
            });
        }
    }
}
