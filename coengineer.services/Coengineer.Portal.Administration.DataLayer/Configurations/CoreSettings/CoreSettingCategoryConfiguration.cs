using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CoreSettingCategoryConfiguration : IEntityTypeConfiguration<CoreSettingCategory>
    {
        public void Configure(EntityTypeBuilder<CoreSettingCategory> builder)
        {
            builder
                .HasMany(coreSettingCategory => coreSettingCategory.CoreSettings)
                .WithOne(coreSetting => coreSetting.CoreSettingCategory)
                .HasForeignKey(coreSettingCategory => coreSettingCategory.CoreSettingCategoryId);

        }
    }
}