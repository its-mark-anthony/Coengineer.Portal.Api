using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public static class ModelBuilderExtension
    {
        public static void UseSnakeCase(this ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.GetTableName().ToSnakeCase());

                foreach (var property in entity.GetProperties())
                    property.SetColumnName(property.GetColumnName().ToSnakeCase());

                foreach (var key in entity.GetKeys())
                    key.SetName(key.GetName().ToSnakeCase());

                foreach (var key in entity.GetForeignKeys())
                    key.PrincipalKey.SetName(key.PrincipalKey.GetName().ToSnakeCase());

                foreach (var index in entity.GetIndexes())
                    index.SetName(index.GetName().ToSnakeCase());
            }
        }

        public static void ConfigureNodaTime(this ModelBuilder modelBuilder)
        {
            var localDateConverter =
                new ValueConverter<LocalDateTime, DateTime>(
                    localDateTime => localDateTime.ToDateTimeUnspecified(),
                    dateTime => LocalDateTime.FromDateTime(dateTime));

            var localTimeConverter =
                new ValueConverter<LocalTime, string>(
                    localTime => localTime.ToStringTime(),
                    stringTime => stringTime.ToLocalTime());

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entity.ClrType.GetProperties().Where(clrProperty => clrProperty.PropertyType == typeof(LocalDateTime) || clrProperty.PropertyType == typeof(LocalDateTime?)))
                {
                    var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);
                    entityTypeBuilder
                        .Property(property.Name)
                        .HasConversion(localDateConverter);
                }

                foreach (var property in entity.ClrType.GetProperties().Where(clrProperty => clrProperty.PropertyType == typeof(LocalTime) || clrProperty.PropertyType == typeof(LocalTime?)))
                {
                    var entityTypeBuilder = modelBuilder.Entity(entity.ClrType);
                    entityTypeBuilder
                        .Property(property.Name)
                        .HasConversion(localTimeConverter);
                }
            }
        }
    }
}
